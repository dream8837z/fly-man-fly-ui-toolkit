using UnityEngine;

namespace FlyManFly
{
    /// 플레이어 설정: 저장(PlayerPrefs)·불러오기·즉시 적용.
    /// 게임 시작 때 자동으로 불러와 적용하므로 씬에 아무것도 붙일 필요가 없다.
    ///
    /// 항목 근거
    ///  - 배경음악·효과음 따로 조절, 진동 끄기: 상위 캐주얼(Squad Busters 등) 공통 구성,
    ///    Game Accessibility Guidelines 기본 단계 "음량을 따로 조절".
    ///  - 30/60 프레임: 안드로이드 FPS throttling 안내(60Hz 화면은 60 또는 30). 30은 배터리 절약.
    ///    Unity 모바일 기본값은 30fps라서 60을 쓰려면 직접 지정해야 한다.
    ///  - 글자 크게, 흔들림·번쩍임 줄이기: 같은 지침의 기본 단계(글자 크기, 움직임 줄이기).
    public static class GameSettings
    {
        const string KBgm = "set_bgm", KSfx = "set_sfx", KHaptic = "set_haptic", KFps = "set_fps",
            KText = "set_bigtext", KMotion = "set_lessmotion", KBgmMute = "set_bgm_mute", KSfxMute = "set_sfx_mute";

        /// 배경음악 음량 0~1 (기본 0.7: 효과음보다 한 단계 작게)
        public static float Bgm { get; private set; } = 0.7f;
        /// 효과음 음량 0~1
        public static float Sfx { get; private set; } = 1f;
        /// 아이콘을 눌러 끈 상태(음량 값은 기억해 둔다)
        public static bool BgmMuted { get; private set; }
        public static bool SfxMuted { get; private set; }
        public static bool Haptic { get; private set; } = true;
        /// 30 또는 60
        public static int TargetFps { get; private set; } = 60;
        public static bool BigText { get; private set; }
        public static bool ReduceMotion { get; private set; }

        /// 실제로 쓰는 음량(끔 반영)
        public static float BgmVolume => BgmMuted ? 0f : Bgm;
        public static float SfxVolume => SfxMuted ? 0f : Sfx;

        /// 글자 크기 배율. Game.cs의 Text(...) 크기에 곱한다.
        public static float TextScale => BigText ? 1.15f : 1f;

        /// 화면 흔들림·번쩍임 배율. 흔들림 세기, 섬광 알파에 곱한다.
        public static float MotionScale => ReduceMotion ? 0.25f : 1f;

        /// 값이 바뀔 때 알림(배경음악 음량 등을 바로 반영하려는 곳에서 구독)
        public static event System.Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            Load();
            Apply();
        }

        public static void Load()
        {
            Bgm = PlayerPrefs.GetFloat(KBgm, 0.7f);
            Sfx = PlayerPrefs.GetFloat(KSfx, 1f);
            BgmMuted = PlayerPrefs.GetInt(KBgmMute, 0) == 1;
            SfxMuted = PlayerPrefs.GetInt(KSfxMute, 0) == 1;
            Haptic = PlayerPrefs.GetInt(KHaptic, 1) == 1;
            TargetFps = PlayerPrefs.GetInt(KFps, 60) == 30 ? 30 : 60;
            BigText = PlayerPrefs.GetInt(KText, 0) == 1;
            ReduceMotion = PlayerPrefs.GetInt(KMotion, 0) == 1;
        }

        public static void Save()
        {
            PlayerPrefs.SetFloat(KBgm, Bgm);
            PlayerPrefs.SetFloat(KSfx, Sfx);
            PlayerPrefs.SetInt(KBgmMute, BgmMuted ? 1 : 0);
            PlayerPrefs.SetInt(KSfxMute, SfxMuted ? 1 : 0);
            PlayerPrefs.SetInt(KHaptic, Haptic ? 1 : 0);
            PlayerPrefs.SetInt(KFps, TargetFps);
            PlayerPrefs.SetInt(KText, BigText ? 1 : 0);
            PlayerPrefs.SetInt(KMotion, ReduceMotion ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// 프레임 제한 등 엔진 설정에 반영한다.
        public static void Apply()
        {
            QualitySettings.vSyncCount = 0; // 모바일은 원래 무시되지만 PC 빌드에서도 targetFrameRate가 먹도록
            Application.targetFrameRate = TargetFps;
            Changed?.Invoke();
        }

        public static void SetBgm(float v) { Bgm = Mathf.Clamp01(v); if (Bgm > 0f) BgmMuted = false; Apply(); }
        public static void SetSfx(float v) { Sfx = Mathf.Clamp01(v); if (Sfx > 0f) SfxMuted = false; Apply(); }
        public static void ToggleBgmMute() { BgmMuted = !BgmMuted; Apply(); }
        public static void ToggleSfxMute() { SfxMuted = !SfxMuted; Apply(); }
        public static void SetHaptic(bool on) { Haptic = on; Apply(); }
        public static void SetFps(int fps) { TargetFps = fps == 30 ? 30 : 60; Apply(); }
        public static void SetBigText(bool on) { BigText = on; Apply(); }
        public static void SetReduceMotion(bool on) { ReduceMotion = on; Apply(); }

        /// 처음 값으로 되돌린다(저장은 Save를 불러야 한다).
        public static void ResetDefaults()
        {
            Bgm = 0.7f; Sfx = 1f; BgmMuted = SfxMuted = false; Haptic = true;
            TargetFps = 60; BigText = false; ReduceMotion = false;
            Apply();
        }
    }
}
