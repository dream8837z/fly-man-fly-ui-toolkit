using UnityEngine;

namespace FlyManFly
{
    /// 처음 몇 판 동안만 보여 주는 손가락 안내(T1: 10초 안에 조작을 알게).
    /// Game.cs 의 OnGUI 에서, 가로 720 기준 GUI.matrix 상태로 매 프레임 부른다.
    ///
    ///   조준 화면:  if (TutorialHint.Want("aim")) TutorialHint.Drag(new Vector2(360, 900), new Vector2(360, 1080), "아래로 끌었다가 놓으면 날아가요!");
    ///   발사한 순간: TutorialHint.Done("aim");
    ///   구르는 중:  if (TutorialHint.Want("flail")) TutorialHint.Tap(new Vector2(360, 900), "톡톡 누르면 더 굴러가요!");
    ///   처음 버둥:  TutorialHint.Done("flail");
    ///
    /// 한 안내는 Done 이 정해진 횟수(기본 2번) 불리면 다시 나오지 않는다. 기록은 PlayerPrefs("hint_<이름>").
    /// 끄기: 설정 초기화와는 별개. 다시 보이게 하려면 TutorialHint.ResetAll().
    public static class TutorialHint
    {
        public static int TimesToShow = 2;
        static readonly string[] Known = { "aim", "flail" };
        static float since = -1f;
        static string showing;

        /// 이 안내를 아직 보여 줘야 하면 true.
        public static bool Want(string name) => PlayerPrefs.GetInt("hint_" + name, 0) < TimesToShow;

        /// 사용자가 안내대로 해냈을 때. 횟수를 올리고 저장한다.
        public static void Done(string name)
        {
            if (!Want(name)) return;
            PlayerPrefs.SetInt("hint_" + name, PlayerPrefs.GetInt("hint_" + name, 0) + 1);
            PlayerPrefs.Save();
            if (showing == name) showing = null;
        }

        public static void ResetAll()
        {
            foreach (var n in Known) PlayerPrefs.DeleteKey("hint_" + n);
            PlayerPrefs.Save();
        }

        static float Clock(string key)
        {
            if (showing != key) { showing = key; since = Time.unscaledTime; }
            return Time.unscaledTime - since;
        }

        /// 손가락이 from 을 눌러 to 까지 끌고 놓는 동작을 1.6초마다 되풀이한다(+ 아래에 글).
        public static void Drag(Vector2 from, Vector2 to, string text)
        {
            if (Event.current.type != EventType.Repaint) return;
            float t = Clock("drag:" + text);
            if (t < 0.4f) return; // 화면이 바뀌자마자 덮지 않게 잠깐 기다림
            float k = Mathf.Repeat(t - 0.4f, 1.6f);
            float press = Mathf.Clamp01(k / 0.2f);                       // 0.0~0.2 누르기
            float move = UiKit.EaseOutCubic(Mathf.Clamp01((k - 0.2f) / 0.8f)); // 0.2~1.0 끌기
            float lift = Mathf.Clamp01((k - 1.1f) / 0.25f);              // 1.1~1.35 떼기
            var tip = Vector2.Lerp(from, to, move);

            // 끌 길: 점선
            var keep = GUI.color;
            int dots = 7;
            for (int i = 0; i <= dots; i++)
            {
                var p = Vector2.Lerp(from, to, i / (float)dots);
                GUI.color = new Color(1f, 1f, 1f, 0.55f * (1f - lift));
                GUI.DrawTexture(new Rect(p.x - 7, p.y - 7, 14, 14), UiKit.Dot);
            }
            // 누른 자리 물결
            float ring = 40f + 40f * press;
            GUI.color = new Color(1f, 1f, 1f, 0.45f * (1f - press * 0.6f) * (1f - lift));
            GUI.DrawTexture(new Rect(from.x - ring * 0.5f, from.y - ring * 0.5f, ring, ring), UiKit.Dot);
            GUI.color = keep;

            DrawFinger(tip, 1f - 0.12f * press * (1f - lift), 1f - lift);
            Caption(to, text);
        }

        /// 손가락이 at 을 톡톡 두 번 누르는 동작을 1.2초마다 되풀이한다.
        public static void Tap(Vector2 at, string text)
        {
            if (Event.current.type != EventType.Repaint) return;
            float t = Clock("tap:" + text);
            if (t < 0.4f) return;
            float k = Mathf.Repeat(t - 0.4f, 1.2f);
            float hit = Mathf.Max(Pulse(k, 0.15f), Pulse(k, 0.45f)); // 톡, 톡
            var keep = GUI.color;
            for (int i = 0; i < 2; i++)
            {
                float rk = Mathf.Clamp01((k - (0.15f + 0.3f * i)) / 0.5f);
                if (rk <= 0f || rk >= 1f) continue;
                float ring = 40f + 90f * rk;
                GUI.color = new Color(1f, 1f, 1f, 0.5f * (1f - rk));
                GUI.DrawTexture(new Rect(at.x - ring * 0.5f, at.y - ring * 0.5f, ring, ring), UiKit.Dot);
            }
            GUI.color = keep;
            DrawFinger(at + new Vector2(10f, 10f) * (1f - hit), 1f - 0.12f * hit, 1f);
            Caption(at + new Vector2(0, 40f), text);
        }

        static float Pulse(float k, float at) => Mathf.Clamp01(1f - Mathf.Abs(k - at) / 0.1f);

        /// finger.png 의 손끝은 그림의 (0.29, 0.64) 자리. 그 점이 tip 에 오게 그린다.
        static void DrawFinger(Vector2 tip, float scale, float alpha)
        {
            const float S = 170f;
            var r = new Rect(tip.x - S * 0.29f, tip.y - S * 0.64f, S, S);
            var tex = UiKit.Icon("finger");
            if (tex == null) return;
            var keep = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            var pivot = tip;
            var m = GUI.matrix;
            GUIUtility.ScaleAroundPivot(new Vector2(scale, scale), pivot);
            GUI.DrawTexture(r, tex, ScaleMode.ScaleToFit, true);
            GUI.matrix = m;
            GUI.color = keep;
        }

        static void Caption(Vector2 near, string text)
        {
            float h = Screen.height * 720f / Mathf.Max(1, Screen.width);
            var r = new Rect(60f, Mathf.Min(near.y + 70f, h - UiKit.SafeBottom - 90f), 600f, 64f);
            UiDraw.Round(r, new Color(0.35f, 0.18f, 0.07f, 0.72f), 32f);
            UiDraw.Label(r, text, 28, Color.white, TextAnchor.MiddleCenter, true);
        }
    }
}
