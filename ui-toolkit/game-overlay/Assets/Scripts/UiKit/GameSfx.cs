using UnityEngine;

namespace FlyManFly
{
    /// 게임 장면 효과음 + 진동을 한 줄씩 부르게 묶은 것. 소리 세기·높이·간격 조절은 여기서 한다.
    /// 값 인자는 모두 0..1 (게임 쪽 최댓값으로 나눠서 넘긴다). 효과음 설정(음량·음소거·진동)을 자동으로 따른다.
    ///
    /// 한 판 흐름에 붙이는 곳(README 의 표 참고):
    ///   조준: 당기는 동안 매 프레임 GameSfx.AimPull(power01)    초록 칸에 들어간 순간 GameSfx.AimSweetSpot()
    ///   발사: GameSfx.Launch(power01)
    ///   비행: 매 프레임 GameSfx.Flight(speed01)                    튕김 GameSfx.Bounce(impact01)
    ///   착지: GameSfx.Land(impact01)   구르기: 매 프레임 GameSfx.Rolling(speed01)   버둥 탭: GameSfx.Flail()
    ///   멈춤: GameSfx.RunEnd()         정산: GameSfx.Coin() / GameSfx.NewRecord() / GameSfx.LevelUp()
    ///   상점: GameSfx.Upgrade() / GameSfx.NotEnough()             버튼: GameSfx.Button()
    public static class GameSfx
    {
        // ---------- 조준 ----------
        static int aimStep = -1;

        /// 당기는 힘이 10% 오를 때마다 '틱' (갈수록 높게). 힘이 줄면 다시 센다.
        public static void AimPull(float power01)
        {
            int step = Mathf.FloorToInt(Mathf.Clamp01(power01) * 10f);
            if (step < aimStep) aimStep = step;
            if (step <= aimStep) return;
            aimStep = step;
            UiKit.Play(UiKit.Sfx.Tick, 0.35f, 0f, 0.85f + step * 0.05f);
            if (step % 3 == 0) UiKit.HapticLight();
        }

        public static void AimSweetSpot()
        {
            UiKit.Play(UiKit.Sfx.Pop, 0.7f, 0f, 1.15f);
            UiKit.HapticMedium();
        }

        public static void Launch(float power01)
        {
            aimStep = -1;
            float p = Mathf.Clamp01(power01);
            UiKit.Play(UiKit.Sfx.Launch, 0.6f + 0.4f * p, 0.03f, 1.1f - 0.25f * p); // 세게 쏠수록 낮고 굵게
            if (p > 0.85f) UiKit.HapticHeavy(); else UiKit.HapticMedium();
            Wind.Ensure();
        }

        // ---------- 비행 ----------
        /// 매 프레임 부른다. 바람 소리가 속도를 따라 커지고 높아진다. 부르지 않으면 0.2초 안에 사라진다.
        public static void Flight(float speed01) => Wind.Target(Mathf.Clamp01(speed01));

        static float lastBounce = -1f;

        public static void Bounce(float impact01)
        {
            if (Time.unscaledTime - lastBounce < 0.08f) return;
            lastBounce = Time.unscaledTime;
            float i = Mathf.Clamp01(impact01);
            UiKit.Play(UiKit.Sfx.Bounce, 0.4f + 0.6f * i, 0.08f, 1.15f - 0.3f * i);
            if (i > 0.4f) UiKit.HapticMedium(); else UiKit.HapticLight();
        }

        // ---------- 착지·구르기 ----------
        public static void Land(float impact01)
        {
            float i = Mathf.Clamp01(impact01);
            UiKit.Play(UiKit.Sfx.Land, 0.5f + 0.5f * i, 0.06f, 1.05f - 0.2f * i);
            if (i > 0.75f)
            {
                UiKit.Play(UiKit.Sfx.HardHit, 0.6f * i, 0.06f);
                UiKit.HapticHeavy();
            }
            else UiKit.HapticMedium();
        }

        static float rollPhase;

        /// 매 프레임 부른다. 빠를수록 풀 밟는 소리가 촘촘하고 크다(최대 초당 9번).
        public static void Rolling(float speed01)
        {
            float s = Mathf.Clamp01(speed01);
            if (s < 0.03f) return;
            rollPhase += Time.deltaTime * Mathf.Lerp(2.5f, 9f, s);
            if (rollPhase < 1f) return;
            rollPhase -= Mathf.Floor(rollPhase);
            UiKit.Play(UiKit.Sfx.Roll, 0.2f + 0.45f * s, 0.12f, 0.9f + 0.25f * s);
        }

        static float lastFlail = -1f;

        public static void Flail()
        {
            if (Time.unscaledTime - lastFlail < 0.06f) return;
            lastFlail = Time.unscaledTime;
            UiKit.Play(UiKit.Sfx.Flail, 0.7f, 0.15f, 1.2f);
            UiKit.HapticLight();
        }

        /// 판이 끝났을 때(멈춤): 바람 끄기 + 둔탁한 마무리
        public static void RunEnd()
        {
            Wind.Target(0f);
            rollPhase = 0f;
            UiKit.Play(UiKit.Sfx.Close, 0.6f, 0f, 0.9f);
        }

        // ---------- 정산·상점·버튼 ----------
        public static void Coin() => UiKit.Play(UiKit.Sfx.Coin, 0.4f, 0.1f, 1.2f);
        public static void NewRecord() { UiKit.Play(UiKit.Sfx.Record, 0.9f, 0f); UiKit.HapticHeavy(); }
        public static void LevelUp() { UiKit.Play(UiKit.Sfx.LevelUp, 0.9f, 0f); UiKit.HapticMedium(); }
        public static void Upgrade() { UiKit.Play(UiKit.Sfx.Upgrade, 0.8f, 0.04f); UiKit.HapticMedium(); }
        public static void NotEnough() { UiKit.Play(UiKit.Sfx.Error, 0.7f, 0f); UiKit.Vibrate(30, 80); }
        public static void Button() { UiKit.Play(UiKit.Sfx.Click, 0.8f); UiKit.HapticLight(); }
        public static void MissionDone() { UiKit.Play(UiKit.Sfx.MissionDone, 0.9f, 0f); UiKit.HapticMedium(); }

        // ---------- 바람(파일 없이 코드로 만든 소리) ----------
        /// 부드러운 잡음을 2초짜리 반복 소리로 만들어 쓴다. 효과음 음량을 따른다.
        static class Wind
        {
            static AudioSource src;
            static float target, level, lastSet = -10f;

            public static void Ensure()
            {
                if (src != null) return;
                var go = new GameObject("UiKitWind");
                Object.DontDestroyOnLoad(go);
                src = go.AddComponent<AudioSource>();
                src.clip = MakeClip();
                src.loop = true;
                src.playOnAwake = false;
                src.spatialBlend = 0f;
                src.volume = 0f;
                go.AddComponent<Pump>();
            }

            public static void Target(float v)
            {
                Ensure();
                target = v;
                lastSet = Time.unscaledTime;
            }

            static void Tick()
            {
                float want = Time.unscaledTime - lastSet > 0.2f ? 0f : target;
                level = Mathf.MoveTowards(level, want, Time.unscaledDeltaTime * 2.5f);
                float vol = Mathf.Pow(level, 1.5f) * 0.45f * GameSettings.SfxVolume;
                if (Time.timeScale == 0f) vol = 0f; // 설정 창 등으로 멈춘 동안 조용히
                src.volume = vol;
                src.pitch = 0.75f + 0.6f * level;
                if (vol > 0.001f && !src.isPlaying) src.Play();
                else if (vol <= 0.001f && src.isPlaying) src.Pause();
            }

            class Pump : MonoBehaviour { void Update() => Tick(); }

            static AudioClip MakeClip()
            {
                const int rate = 22050, n = rate * 2, fade = rate / 4;
                var data = new float[n];
                var rng = new System.Random(7);
                float lp1 = 0f, lp2 = 0f;
                for (int i = 0; i < n; i++)
                {
                    float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                    lp1 += (white - lp1) * 0.06f; // 두 번 거른 잡음 = '쉬이익' 바람
                    lp2 += (lp1 - lp2) * 0.12f;
                    float gust = 0.75f + 0.25f * Mathf.Sin(i * Mathf.PI * 2f / (n - fade)); // 반복 길이에 딱 맞춘 너울 1회
                    data[i] = lp2 * 3.2f * gust;
                }
                // 끝과 처음을 겹쳐 이음매 없이 반복되게
                for (int i = 0; i < fade; i++)
                {
                    float k = i / (float)fade;
                    data[i] = data[i] * k + data[n - fade + i] * (1f - k);
                }
                var clip = AudioClip.Create("wind", n - fade, 1, rate, false);
                var trimmed = new float[n - fade];
                System.Array.Copy(data, trimmed, n - fade);
                clip.SetData(trimmed, 0);
                return clip;
            }
        }
    }
}
