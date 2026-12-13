using System.Collections.Generic;
using UnityEngine;

namespace FlyManFly
{
    /// OnGUI 화면용 도구 모음: 한글 폰트, 점토 아이콘, 효과음, 진동, 팝 애니메이션, 숫자 굴리기.
    /// 모든 자원은 Resources 폴더에서 읽으므로 씬 설정이 필요 없다. 없는 자원은 조용히 건너뛴다.
    public static class UiKit
    {
        // ---------- 폰트 ----------
        static Font body, title;

        /// 본문용 둥근 글꼴(Jua). 없으면 null → 기본 글꼴 유지.
        public static Font Body => body ? body : body = Resources.Load<Font>("Fonts/Jua-Regular");

        /// 큰 숫자·제목용 굵은 글꼴(Black Han Sans).
        public static Font Title => title ? title : title = Resources.Load<Font>("Fonts/BlackHanSans-Regular");

        /// GUIStyle에 글꼴을 입힌다. 두 글꼴 모두 '·', '●', '○'가 없으니 그런 기호는 DotProgress로 그린다.
        public static void ApplyFont(GUIStyle style, bool isTitle = false)
        {
            var f = isTitle ? Title : Body;
            if (f != null) style.font = f;
        }

        // ---------- 아이콘 ----------
        static readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();

        /// Resources/Icons/{name}.png. 새 미션 아이콘: check, m_far, m_roll, m_high, m_tap, m_perfect, chest
        public static Texture2D Icon(string name) => Load("Icons/" + name);

        /// Resources/{path}.png 를 한 번만 읽어 둔다. 예: "Title/title_logo"
        public static Texture2D Load(string path)
        {
            if (!icons.TryGetValue(path, out var t))
            {
                t = Resources.Load<Texture2D>(path);
                icons[path] = t;
            }
            return t;
        }

        /// Resources/Particles/{name}.png (Kenney Particle Pack, 128px로 줄임). 예: star_01, spark_03, smoke_02, dirt_01
        public static Texture2D Particle(string name) => Load("Particles/" + name);

        // ---------- 효과음 ----------
        /// 추천 매핑(들어 보고 바꿀 것). 같은 이름 뒤 _000.._002 변형이 있는 것은 무작위로 고른다.
        /// 원시 시대·점토 톤에 맞춰 버튼은 전자음 대신 나무 두드리는 소리를 쓴다.
        public static class Sfx
        {
            public const string Click = "impactWood_light";   // + 변형: 버튼
            public const string Open = "drop_002";            // 패널 열기
            public const string Close = "drop_001";           // 패널 닫기
            public const string Error = "error_004";          // 코인 부족 등
            public const string Tick = "tick_001";             // 숫자 올라갈 때
            public const string Pop = "pluck_001";             // 칩·배지 튀어나올 때
            public const string Coin = "impactBell_heavy";   // + 변형, 작게(0.4) 쓰기 권장
            public const string MissionDone = "confirmation_002";
            public const string Chest = "jingles_PIZZI01";
            public const string Record = "jingles_PIZZI07";
            public const string Land = "impactSoft_heavy";      // + 변형
            public const string Roll = "footstep_grass";        // + 변형
            public const string Crash = "impactPunch_medium";   // + 변형
            public const string Bounce = "impactPlank_medium"; // + 변형
            public const string Start = "jingles_PIZZI00";      // 시작 화면에서 눌렀을 때
            public const string Launch = "pluck_002";           // 발사(새총 줄 튕김)
            public const string Flail = "impactSoft_medium";    // + 변형: 구르며 버둥
            public const string HardHit = "impactPunch_heavy";  // + 변형: 세게 부딪힘
            public const string Upgrade = "impactBell_heavy";   // + 변형: 업그레이드 구매(크게)
            public const string LevelUp = "jingles_PIZZI04";
            public const string ChestShake = "impactWood_light"; // + 변형
        }

        const int Voices = 8;
        static AudioSource[] voices;
        static int nextVoice;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();


        static AudioClip Clip(string name)
        {
            if (!clips.TryGetValue(name, out var c))
            {
                c = Resources.Load<AudioClip>("Sfx/" + name);
                if (c == null) // 변형 묶음 이름이면 _000.._004 중 있는 것을 고른다
                {
                    int pick = Random.Range(0, 3);
                    c = Resources.Load<AudioClip>("Sfx/" + name + "_00" + pick);
                    if (c == null) c = Resources.Load<AudioClip>("Sfx/" + name + "_000");
                    return c; // 변형은 매번 새로 고르도록 캐시하지 않는다(Resources가 자체 캐시함)
                }
                clips[name] = c;
            }
            return c;
        }

        /// 효과음 재생. pitchJitter만큼 음높이를 흔들어 반복음이 덜 거슬리게 한다.
        public static void Play(string name, float volume = 1f, float pitchJitter = 0.05f, float pitch = 1f)
        {
            float vol = volume * GameSettings.SfxVolume;
            if (vol <= 0.001f) return;
            var clip = Clip(name);
            if (clip == null) return;
            if (voices == null)
            {
                var go = new GameObject("UiKitAudio");
                Object.DontDestroyOnLoad(go);
                voices = new AudioSource[Voices];
                for (int i = 0; i < Voices; i++)
                {
                    voices[i] = go.AddComponent<AudioSource>();
                    voices[i].playOnAwake = false;
                    voices[i].spatialBlend = 0f;
                }
            }
            var src = voices[nextVoice];
            nextVoice = (nextVoice + 1) % Voices;
            src.pitch = pitch + Random.Range(-pitchJitter, pitchJitter);
            src.PlayOneShot(clip, vol);
        }

        // ---------- 배경음악 ----------
        static AudioSource bgmA, bgmB;
        static string bgmName;
        static float bgmFade = 1f, bgmFadeStart;
        const float BgmFadeTime = 0.8f;

        /// Resources/Bgm/{name} 을 반복 재생한다. 다른 곡이 나오고 있으면 0.8초 동안 교차한다.
        /// 곡 파일이 없으면 아무것도 하지 않는다(BGM 후보는 README 참고, 들어 보고 고를 것).
        public static void PlayBgm(string name)
        {
            if (name == bgmName) return;
            var clip = Resources.Load<AudioClip>("Bgm/" + name);
            if (clip == null) return;
            EnsureBgm();
            var t = bgmA; bgmA = bgmB; bgmB = t;      // A = 새 곡, B = 나가는 곡
            bgmA.clip = clip;
            bgmA.volume = 0f;
            bgmA.Play();
            bgmName = name;
            bgmFadeStart = Time.unscaledTime;
            bgmFade = 0f;
        }

        public static void StopBgm()
        {
            if (bgmA != null) bgmA.Stop();
            if (bgmB != null) bgmB.Stop();
            bgmName = null;
        }

        static void EnsureBgm()
        {
            if (bgmA != null) return;
            var go = new GameObject("UiKitBgm");
            Object.DontDestroyOnLoad(go);
            bgmA = go.AddComponent<AudioSource>();
            bgmB = go.AddComponent<AudioSource>();
            foreach (var s in new[] { bgmA, bgmB }) { s.loop = true; s.playOnAwake = false; s.spatialBlend = 0f; }
            go.AddComponent<BgmPump>();
            GameSettings.Changed += UpdateBgmVolume;
        }

        static void UpdateBgmVolume()
        {
            if (bgmA == null) return;
            bgmFade = Mathf.Clamp01((Time.unscaledTime - bgmFadeStart) / BgmFadeTime);
            float v = GameSettings.BgmVolume;
            bgmA.volume = v * bgmFade;
            bgmB.volume = v * (1f - bgmFade);
            if (bgmFade >= 1f && bgmB.isPlaying) bgmB.Stop();
        }

        /// 교차 재생 동안만 매 프레임 음량을 맞춘다.
        class BgmPump : MonoBehaviour
        {
            void Update() { if (bgmFade < 1f || (bgmB != null && bgmB.isPlaying)) UpdateBgmVolume(); }
        }

        // ---------- 진동 ----------

        public static void HapticLight() => Vibrate(12, 60);
        public static void HapticMedium() => Vibrate(25, 140);
        public static void HapticHeavy() => Vibrate(45, 255);

        /// 안드로이드 8.0+ 짧은 진동(밀리초, 세기 1~255). iOS·에디터·PC는 아무것도 하지 않는다.
        /// iOS까지 섬세한 진동이 필요하면 Nice Vibrations(MIT)를 설치하고 이 함수 안만 바꾼다.
        public static void Vibrate(long ms, int amplitude)
        {
            if (!GameSettings.Haptic) return;
#if UNITY_ANDROID
            // Unity는 스크립트에 Handheld.Vibrate 참조가 있을 때만 VIBRATE 권한을 매니페스트에 넣는다.
            // 권한이 없으면 아래 호출이 보안 예외로 조용히 실패하므로, 실행되지 않는 참조를 남겨 둔다.
            if (neverTrue) Handheld.Vibrate();
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    if (vibrator == null) return;
                    if (version.GetStatic<int>("SDK_INT") >= 26)
                    {
                        using (var effect = new AndroidJavaClass("android.os.VibrationEffect"))
                        using (var e = effect.CallStatic<AndroidJavaObject>("createOneShot", ms, Mathf.Clamp(amplitude, 1, 255)))
                            vibrator.Call("vibrate", e);
                    }
                    else vibrator.Call("vibrate", ms);
                }
            }
            catch (System.Exception) { /* 진동 없는 기기 */ }
#endif
        }

#if UNITY_ANDROID
        static readonly bool neverTrue = System.DateTime.Now.Year < 2000;
#endif

        // ---------- 안전 영역(노치·상태바) ----------
        /// 화면 위쪽에서 피해야 할 높이(가로 720 기준 단위). 노치 없는 기기는 0.
        public static float SafeTop => (Screen.height - Screen.safeArea.yMax) * 720f / Mathf.Max(1, Screen.width);

        /// 화면 아래쪽에서 피해야 할 높이(홈 표시줄 등, 720 기준 단위).
        public static float SafeBottom => Screen.safeArea.yMin * 720f / Mathf.Max(1, Screen.width);

        // ---------- 움직임(OnGUI용) ----------
        public static float EaseOutBack(float t, float s = 1.70158f)
        {
            t = Mathf.Clamp01(t) - 1f;
            return t * t * ((s + 1f) * t + s) + 1f;
        }

        public static float EaseOutCubic(float t)
        {
            t = 1f - Mathf.Clamp01(t);
            return 1f - t * t * t;
        }

        /// 팝: 0→peak→1 (등장), since = 시작 시각(Time.unscaledTime 기준)
        public static float PopIn(float since, float duration = 0.25f, float peak = 1.2f)
        {
            float t = (Time.unscaledTime - since) / duration;
            if (t >= 1f) return 1f;
            if (t < 0.6f) return Mathf.Lerp(0f, peak, EaseOutCubic(t / 0.6f));
            return Mathf.Lerp(peak, 1f, EaseOutCubic((t - 0.6f) / 0.4f));
        }

        /// 펀치: 1→peak→1 (이미 있는 것을 강조. 레벨업 배지 1→1.2→1 0.3초 등)
        public static float Punch(float since, float duration = 0.3f, float peak = 1.2f)
        {
            float t = (Time.unscaledTime - since) / duration;
            if (t <= 0f || t >= 1f) return 1f;
            return 1f + (peak - 1f) * Mathf.Sin(t * Mathf.PI) * (1f - t * 0.3f);
        }

        /// rect 중심을 기준으로 scale을 적용해 draw를 그린다. GUI.matrix를 원래대로 돌려 놓는다.
        public static void Scaled(Rect rect, float scale, System.Action draw)
        {
            if (Mathf.Approximately(scale, 1f)) { draw(); return; }
            var keep = GUI.matrix;
            Vector2 pivot = rect.center;
            GUIUtility.ScaleAroundPivot(new Vector2(scale, scale), pivot);
            draw();
            GUI.matrix = keep;
        }

        // ---------- 숫자 굴리기 ----------
        /// 코인·거리 숫자가 목표값까지 빠르게 따라 올라가게 한다. 화면마다 하나씩 들고 쓴다.
        public class Counter
        {
            public double Shown;
            double lastTick;

            /// halfLife초마다 남은 차이가 절반으로 준다. 올라가는 동안 tickSound를 짧게 울린다.
            public double Step(double target, float halfLife = 0.12f, string tickSound = null)
            {
                double before = Shown;
                float k = 1f - Mathf.Pow(0.5f, Time.unscaledDeltaTime / Mathf.Max(0.01f, halfLife));
                Shown += (target - Shown) * k;
                if (System.Math.Abs(target - Shown) < 0.5) Shown = target;
                if (tickSound != null && (long)Shown != (long)before && Time.unscaledTime - lastTick > 0.06f)
                {
                    lastTick = Time.unscaledTime;
                    Play(tickSound, 0.35f, 0.1f);
                }
                return Shown;
            }

            public void Snap(double value) => Shown = value;
        }

        // ---------- 그림 도우미 ----------
        static Texture2D dot;

        /// 부드러운 원 텍스처(흰색, 색은 GUI.color로 입힌다).
        public static Texture2D Dot
        {
            get
            {
                if (dot) return dot;
                const int n = 64;
                dot = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var px = new Color32[n * n];
                float r = n * 0.5f - 1f;
                for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - n * 0.5f) * (x + 0.5f - n * 0.5f) + (y + 0.5f - n * 0.5f) * (y + 0.5f - n * 0.5f));
                    byte a = (byte)(Mathf.Clamp01(r - d + 0.5f) * 255);
                    px[y * n + x] = new Color32(255, 255, 255, a);
                }
                dot.SetPixels32(px);
                dot.Apply();
                return dot;
            }
        }

        /// "●●○" 대신 쓰는 진행 점. filled개는 on 색, 나머지는 off 색. 마지막으로 채운 점은 popSince부터 튀어나온다.
        public static void DotProgress(Rect r, int filled, int total, Color on, Color off, float popSince = -10f)
        {
            float size = r.height, gap = total > 1 ? (r.width - size * total) / (total - 1) : 0f;
            var keep = GUI.color;
            for (int i = 0; i < total; i++)
            {
                var cell = new Rect(r.x + i * (size + gap), r.y, size, size);
                bool isOn = i < filled;
                float s = isOn && i == filled - 1 ? PopIn(popSince) : 1f;
                GUI.color = isOn ? on : off;
                Scaled(cell, s, () => GUI.DrawTexture(cell, Dot));
            }
            GUI.color = keep;
        }

        /// 아이콘이 있으면 그리고 true. 없으면 false(호출한 쪽이 기존 그림으로 대신 그린다).
        public static bool DrawIcon(Rect r, string name, float scale = 1f)
        {
            var t = Icon(name);
            if (t == null) return false;
            Scaled(r, scale, () => GUI.DrawTexture(r, t, ScaleMode.ScaleToFit, true));
            return true;
        }
    }
}
