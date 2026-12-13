using System.Collections;
using UnityEngine;

namespace FlyManFly
{
    /// 앱 시작 화면. 씬이 뜨기 전에 스스로 나타나 자원을 미리 불러오고, 다 되면 "눌러서 시작"을 띄운다.
    /// 씬이나 Game.cs 에 아무것도 붙이지 않아도 된다(Game.cs 의 터치는 SettingsPanel.BlocksTouch 가 막는다).
    ///
    /// 바꿀 수 있는 것(Game.cs 의 Awake/Start 에서):
    ///   LoadingScreen.TapToStart = false;          // 다 불러오면 바로 닫기
    ///   LoadingScreen.Tips = new[] { "…", "…" };   // 아래 팁 문장
    ///   LoadingScreen.ExtraProgress = () => 0..1;  // 게임 쪽 준비 진행(다 되면 1). 없으면 무시
    ///   LoadingScreen.Closed += () => { … };       // 닫힌 뒤 할 일(첫 BGM 등)
    public static class LoadingScreen
    {
        public static bool IsShowing { get; private set; }
        public static bool TapToStart = true;
        public static float MinSeconds = 1.6f;   // 너무 빨리 깜박이며 사라지지 않게
        public static string TitleBgm = "title"; // Resources/Bgm/title 이 있으면 재생
        public static System.Func<float> ExtraProgress;
        public static event System.Action Closed;

        /// 게임 규칙에 맞게 고칠 것(지금 문장은 예시).
        public static string[] Tips =
        {
            "초록 칸에서 손을 떼면 더 멀리 날아가요",
            "구르는 동안 화면을 톡톡! 더 멀리 굴러가요",
            "돌 돈을 모아 업그레이드하세요",
            "미션을 끝내면 상자를 받아요",
        };

        static Host host;
        static float shownAt, progress, readyAt = -1f, closingAt = -1f, savedTimeScale = 1f;
        static int tip;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Spawn()
        {
            if (host != null) return;
            var go = new GameObject("LoadingScreen");
            Object.DontDestroyOnLoad(go);
            host = go.AddComponent<Host>();
            IsShowing = true;
            shownAt = Time.unscaledTime;
            tip = Random.Range(0, Mathf.Max(1, Tips.Length));
        }

        class Host : MonoBehaviour
        {
            IEnumerator Start()
            {
                savedTimeScale = Time.timeScale;
                Time.timeScale = 0f; // 뒤에서 게임이 먼저 움직이지 않게
                UiKit.PlayBgm(TitleBgm);

                // 시작 화면 그림 먼저, 그다음 나머지 자원. 단계마다 한 프레임씩 쉬어 화면이 멈추지 않게.
                string[] steps = { "Title", "Fonts", "Icons", "Particles", "Sfx" };
                for (int i = 0; i < steps.Length; i++)
                {
                    if (steps[i] == "Sfx") Resources.LoadAll<AudioClip>("Sfx");
                    else if (steps[i] == "Fonts") Resources.LoadAll<Font>("Fonts");
                    else Resources.LoadAll<Texture2D>(steps[i]);
                    progress = (i + 1f) / steps.Length;
                    yield return null;
                }
                // 게임 쪽 준비를 기다린다(있으면)
                while (ExtraProgress != null && ExtraProgress() < 1f) yield return null;
                while (Time.unscaledTime - shownAt < MinSeconds) yield return null;
                readyAt = Time.unscaledTime;
                if (!TapToStart) BeginClose();
            }

            void OnGUI()
            {
                GUI.depth = -2000; // 설정 창(-1000)보다도 위
                Draw();
                var e = Event.current;
                if (e.isMouse || e.type == EventType.ScrollWheel) e.Use(); // 뒤로 터치가 새지 않게
            }
        }

        static float Shown => ExtraProgress == null ? progress : progress * 0.6f + Mathf.Clamp01(ExtraProgress()) * 0.4f;

        static void BeginClose()
        {
            if (closingAt >= 0f) return;
            closingAt = Time.unscaledTime;
        }

        static void Finish()
        {
            IsShowing = false;
            Time.timeScale = savedTimeScale;
            UiDraw.Alpha = 1f;
            if (host != null) Object.Destroy(host.gameObject);
            Closed?.Invoke();
        }

        static Texture2D sky;

        static Texture2D SkyGradient()
        {
            if (sky) return sky;
            sky = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            Color top = UiDraw.Hex("BFE8FA"), bottom = UiDraw.Sky;
            for (int y = 0; y < 64; y++) sky.SetPixel(0, y, Color.Lerp(bottom, top, y / 63f));
            sky.Apply();
            return sky;
        }

        static void Draw()
        {
            const float FadeTime = 0.35f;
            float now = Time.unscaledTime, t = now - shownAt;
            float motion = GameSettings.MotionScale;
            if (closingAt >= 0f)
            {
                UiDraw.Alpha = 1f - Mathf.Clamp01((now - closingAt) / FadeTime);
                if (UiDraw.Alpha <= 0f) { Finish(); return; }
            }
            var keep = GUI.matrix;
            float h = UiDraw.Begin720(), top = UiKit.SafeTop, bottom = UiKit.SafeBottom;

            // 하늘
            GUI.DrawTexture(new Rect(0, 0, 720, h), SkyGradient(), ScaleMode.StretchToFill, false, 0,
                new Color(1, 1, 1, UiDraw.Alpha), 0, 0);

            // 구름: 천천히 흘러감(움직임 줄이기면 거의 멈춤)
            var cloud = UiKit.Load("Title/title_cloud");
            for (int i = 0; i < 4; i++)
            {
                float speed = (12f + i * 5f) * motion;
                float x = Mathf.Repeat(i * 290f + t * speed, 720f + 360f) - 300f;
                float y = top + 330f + i * 120f + (i % 2) * 30f;
                float w = 260f - i * 35f;
                UiDraw.Tex(new Rect(x, y, w, w * 0.5f), cloud, new Color(1, 1, 1, 0.95f - i * 0.1f));
            }

            // 언덕(화면 아래). 그림 비율 2:1
            float groundH = 360f;
            UiDraw.Tex(new Rect(0, h - groundH, 720, groundH), UiKit.Load("Title/title_ground"));

            // 날아가는 원시인: 둥실둥실 + 살짝 회전
            float bob = Mathf.Sin(t * 2.2f) * 16f * motion;
            float tilt = Mathf.Sin(t * 1.4f) * 8f * motion;
            float manY = Mathf.Lerp(top + 470f, h - groundH - 60f, 0.5f) + bob;
            float enter = UiKit.EaseOutBack(Mathf.Clamp01((t - 0.15f) / 0.6f));
            var man = new Rect(360f - 180f + (1f - enter) * -460f, manY - 180f, 360f, 360f);
            UiDraw.TexRotated(man, UiKit.Load("Title/title_man"), tilt);

            // 제목: 처음에 튀어나오고 이후 아주 작게 숨쉬기
            float pop = motion < 0.5f ? 1f : UiKit.PopIn(shownAt, 0.45f, 1.12f);
            float breathe = 1f + Mathf.Sin(t * 1.8f) * 0.015f * motion;
            var logo = new Rect(40f, top + 60f, 640f, 400f);
            UiKit.Scaled(logo, pop * breathe, () => UiDraw.Tex(logo, UiKit.Load("Title/title_logo")));

            // 아래: 불러오는 막대 또는 "눌러서 시작"
            float baseY = h - bottom - 170f;
            if (readyAt < 0f || !TapToStart)
            {
                var bar = new Rect(130f, baseY, 460f, 30f);
                UiDraw.Round(new Rect(bar.x - 6f, bar.y - 6f + 5f, bar.width + 12f, bar.height + 12f), UiDraw.StoneDark, 21f);
                UiDraw.Round(new Rect(bar.x - 6f, bar.y - 6f, bar.width + 12f, bar.height + 12f), UiDraw.Stone, 21f);
                UiDraw.Bar(bar, Shown, UiDraw.CreamDark, UiDraw.Orange);
                // 막대 끝에서 굴러가는 돌 돈
                float cx = bar.x + Mathf.Max(bar.height, bar.width * Shown) - 4f;
                var coin = new Rect(cx - 26f, bar.center.y - 26f, 52f, 52f);
                UiDraw.TexRotated(coin, UiKit.Icon("coin"), Shown * 720f);
                UiDraw.ShadowLabel(new Rect(0, baseY + 44f, 720, 44), "불러오는 중 " + Mathf.RoundToInt(Shown * 100f) + "%",
                    26, Color.white, false, 3f);
            }
            else
            {
                float pulse = 1f + Mathf.Sin((now - readyAt) * 5f) * 0.05f * Mathf.Max(0.3f, motion);
                var r = new Rect(110f, baseY - 20f, 500f, 92f);
                float appear = UiKit.PopIn(readyAt, 0.3f, 1.1f);
                UiKit.Scaled(r, appear * pulse, () =>
                {
                    UiDraw.Slab(r, UiDraw.Green, UiDraw.GreenDark, 46f, 7f);
                    UiDraw.Label(r, "눌러서 시작!", 38, Color.white, TextAnchor.MiddleCenter, true);
                });
                var e = Event.current;
                if (closingAt < 0f && e.type == EventType.MouseUp)
                {
                    UiKit.Play(UiKit.Sfx.Start, 0.9f, 0f);
                    UiKit.HapticMedium();
                    BeginClose();
                }
            }

            // 팁 한 줄
            if (Tips != null && Tips.Length > 0)
            {
                UiDraw.Round(new Rect(40, h - bottom - 72f, 640, 44), new Color(0.35f, 0.18f, 0.07f, 0.45f), 22f);
                UiDraw.ShadowLabel(new Rect(20, h - bottom - 70f, 680, 40), Tips[tip % Tips.Length], 24, UiDraw.Cream, false, 3f);
            }

            GUI.matrix = keep;
        }
    }
}
