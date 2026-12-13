using System.Collections.Generic;
using UnityEngine;

namespace FlyManFly
{
    /// 미션 한 줄에 필요한 값. 게임의 미션 데이터에서 채워 넘긴다.
    public struct MissionView
    {
        public string Icon;      // m_far, m_roll, m_high, m_tap, m_perfect …
        public string Title;     // "한 번에 580m 구르기"
        public double Current, Goal;
        public string Unit;      // "m", "번" … (없으면 숫자만)
        public int Reward;       // 돌 돈 보상
        public bool Done, Claimed;
    }

    /// 미션 카드, "미션 완료!" 알림, 상자 열기 화면.
    ///   카드:   if (MissionUi.Card(new Rect(40, y, 640, 132), view)) { /* 받기 눌림: 보상 지급 */ }
    ///   알림:   MissionUi.Toast("m_roll", "미션 완료!", "한 번에 580m 구르기");   (게임 어디서든 한 번 부르면 위에서 내려옴)
    ///   상자:   MissionUi.OpenChest(120, () => coins += 120);                  (보상 받기를 누르면 콜백)
    /// 알림과 상자 화면은 스스로 맨 위에 그린다(설정 창보다 아래). 상자 화면이 떠 있으면 SettingsPanel.BlocksTouch 가 true.
    public static class MissionUi
    {
        // ---------- 카드 ----------
        static readonly Dictionary<string, float> doneSince = new Dictionary<string, float>();

        /// 미션 카드 하나(권장 640x132, 가로 720 기준 GUI.matrix 상태에서). 완료·미수령이면 "받기" 버튼이 나오고 누른 프레임에 true.
        public static bool Card(Rect r, MissionView m)
        {
            bool claimable = m.Done && !m.Claimed;
            if (claimable && !doneSince.ContainsKey(m.Title)) doneSince[m.Title] = Time.unscaledTime;
            float since = doneSince.TryGetValue(m.Title, out var s) ? s : -10f;

            UiDraw.Slab(r, m.Claimed ? UiDraw.CreamDark : UiDraw.Cream, claimable ? UiDraw.GreenDark : UiDraw.CreamDark, 28f, 7f);
            if (claimable) // 완료된 카드는 초록 테두리로 눈에 띄게(색만이 아니라 버튼 글자로도 알림)
            {
                UiDraw.Round(new Rect(r.x - 4, r.y - 4, r.width + 8, r.height + 8), UiDraw.Green, 32f);
                UiDraw.Round(r, UiDraw.Cream, 28f);
            }

            float pad = 18f, iconS = r.height - 2 * pad;
            var iconR = new Rect(r.x + pad, r.y + pad, iconS, iconS);
            UiDraw.Round(iconR, m.Done ? new Color(0.36f, 0.78f, 0.25f, 0.18f) : new Color(0.24f, 0.70f, 0.78f, 0.15f), 22f);
            var ic = UiKit.Icon(m.Icon);
            UiDraw.Tex(new Rect(iconR.x + 6, iconR.y + 6, iconS - 12, iconS - 12), ic);
            if (m.Done) UiDraw.Tex(new Rect(iconR.xMax - 40, iconR.yMax - 40, 46, 46), UiKit.Icon("check"));

            float tx = iconR.xMax + 18f, right = r.xMax - pad, btnW = 150f;
            float textRight = right - btnW - 14f;
            UiDraw.Label(new Rect(tx, r.y + pad - 4, textRight - tx, 44), m.Title, 27, UiDraw.Ink, TextAnchor.MiddleLeft, true);

            // 진행 막대 + 숫자
            double cur = System.Math.Min(m.Current, m.Goal);
            float t = m.Goal > 0 ? (float)(cur / m.Goal) : 0f;
            var bar = new Rect(tx, r.y + r.height * 0.5f + 6f, textRight - tx, 20f);
            UiDraw.Bar(bar, t, UiDraw.CreamDark, m.Done ? UiDraw.Green : UiDraw.Teal);
            string unit = m.Unit ?? "";
            UiDraw.Label(new Rect(tx, bar.yMax + 2, bar.width, 30), UiDraw.Num(cur) + " / " + UiDraw.Num(m.Goal) + unit, 21,
                new Color(0.35f, 0.18f, 0.07f, 0.75f), TextAnchor.MiddleLeft);

            // 오른쪽: 보상 또는 받기 버튼
            var slot = new Rect(right - btnW, r.y + (r.height - 76f) * 0.5f, btnW, 76f);
            if (claimable)
            {
                bool hit = false;
                float pulse = 1f + 0.05f * Mathf.Sin((Time.unscaledTime - since) * 6f) * GameSettings.MotionScale;
                float pop = UiKit.PopIn(since, 0.3f, 1.15f);
                UiKit.Scaled(slot, pop * pulse, () => hit = UiDraw.Button(slot, "받기", UiDraw.Green, UiDraw.GreenDark, 30));
                if (hit) doneSince.Remove(m.Title);
                return hit;
            }
            if (m.Claimed)
            {
                UiDraw.Label(slot, "받음", 26, UiDraw.StoneDark, TextAnchor.MiddleCenter, true);
                return false;
            }
            UiDraw.Tex(new Rect(slot.x + 4, slot.y + 12, 52, 52), UiKit.Icon("coin"));
            UiDraw.Label(new Rect(slot.x + 60, slot.y, slot.width - 60, slot.height), "+" + UiDraw.Num(m.Reward), 30,
                UiDraw.OrangeDark, TextAnchor.MiddleLeft, true);
            return false;
        }

        // ---------- 알림 ----------
        struct ToastItem { public string Icon, Head, Text; }
        static readonly Queue<ToastItem> toasts = new Queue<ToastItem>();
        static ToastItem current;
        static float toastAt = -10f;
        const float ToastTime = 2.4f;

        /// 위에서 내려왔다가 2.4초 뒤 올라가는 알림. 여러 개면 차례로 나온다. 소리·진동 포함.
        public static void Toast(string icon, string head, string text)
        {
            EnsureHost();
            toasts.Enqueue(new ToastItem { Icon = icon, Head = head, Text = text });
        }

        static void DrawToast(float h)
        {
            float now = Time.unscaledTime;
            if (now - toastAt > ToastTime)
            {
                if (toasts.Count == 0) return;
                current = toasts.Dequeue();
                toastAt = now;
                GameSfx.MissionDone();
            }
            float k = now - toastAt;
            float inT = UiKit.EaseOutBack(Mathf.Clamp01(k / 0.35f)), outT = UiKit.EaseOutCubic(Mathf.Clamp01((k - (ToastTime - 0.3f)) / 0.3f));
            float y = Mathf.Lerp(-140f, UiKit.SafeTop + 24f, inT) - outT * 170f;
            var r = new Rect(60f, y, 600f, 110f);
            UiDraw.Slab(r, UiDraw.Cream, UiDraw.GreenDark, 30f, 7f);
            UiDraw.Round(new Rect(r.x, r.y, 14f, r.height), UiDraw.Green, 7f);
            UiDraw.Tex(new Rect(r.x + 28, r.y + 15, 80, 80), UiKit.Icon(current.Icon));
            UiDraw.Tex(new Rect(r.x + 78, r.y + 58, 40, 40), UiKit.Icon("check"));
            UiDraw.Label(new Rect(r.x + 128, r.y + 14, r.width - 150, 44), current.Head, 30, UiDraw.GreenDark, TextAnchor.MiddleLeft, true);
            UiDraw.Label(new Rect(r.x + 128, r.y + 56, r.width - 150, 40), current.Text, 24, UiDraw.Ink, TextAnchor.MiddleLeft);
        }

        // ---------- 상자 ----------
        public static bool IsChestOpen { get; private set; }
        static int chestCoins;
        static System.Action chestDone;
        static float chestAt, openedAt = -1f;
        static int shakeTicks;
        static readonly UiKit.Counter chestCounter = new UiKit.Counter();

        /// 상자 열기 화면: 흔들림(0.9초) → 열림(반짝) → 돌 돈 숫자가 올라감 → "받기"를 누르면 onClaim.
        public static void OpenChest(int coins, System.Action onClaim)
        {
            EnsureHost();
            IsChestOpen = true;
            chestCoins = coins;
            chestDone = onClaim;
            chestAt = Time.unscaledTime;
            openedAt = -1f;
            shakeTicks = 0;
            chestCounter.Snap(0);
            UiKit.Play(UiKit.Sfx.Open, 0.8f);
        }

        static void DrawChest(float h)
        {
            float now = Time.unscaledTime, k = now - chestAt, motion = GameSettings.MotionScale;
            UiDraw.Fill(new Rect(0, 0, 720, h), new Color(0.12f, 0.06f, 0.02f, 0.7f * Mathf.Clamp01(k / 0.2f)));
            var center = new Vector2(360f, h * 0.42f);
            const float ShakeTime = 0.9f;

            if (openedAt < 0f)
            {
                // 흔들림: 점점 세지며 나무 소리 3번
                float a = Mathf.Clamp01(k / ShakeTime);
                float ang = Mathf.Sin(k * 38f) * (4f + 10f * a) * Mathf.Max(0.3f, motion);
                int tick = Mathf.FloorToInt(a * 3f);
                if (tick > shakeTicks && tick <= 3)
                {
                    shakeTicks = tick;
                    UiKit.Play(UiKit.Sfx.ChestShake, 0.6f + 0.15f * tick, 0.05f, 0.9f + 0.1f * tick);
                    UiKit.HapticLight();
                }
                var r = new Rect(center.x - 150f, center.y - 150f, 300f, 300f);
                UiDraw.TexRotated(r, UiKit.Icon("chest"), ang, UiKit.PopIn(chestAt, 0.3f, 1.15f));
                UiDraw.ShadowLabel(new Rect(0, center.y + 170f, 720, 60), "상자를 여는 중…", 32, Color.white, true);
                if (k >= ShakeTime)
                {
                    openedAt = now;
                    UiKit.Play(UiKit.Sfx.Chest, 1f, 0f);
                    UiKit.HapticHeavy();
                }
                return;
            }

            float o = now - openedAt;
            // 뒤에서 도는 햇살 + 부드러운 빛 + 퍼지는 반짝이
            var glow = new Rect(center.x - 280f, center.y - 280f, 560f, 560f);
            float g = UiKit.PopIn(openedAt, 0.4f, 1.1f);
            var keepC = GUI.color;
            GUI.color = new Color(1f, 0.9f, 0.5f, 0.55f * UiDraw.Alpha);
            var keepM = GUI.matrix;
            GUIUtility.RotateAroundPivot(o * 20f * motion, glow.center);
            UiKit.Scaled(glow, g, () => GUI.DrawTexture(glow, UiDraw.Rays));
            GUI.matrix = keepM;
            GUI.color = new Color(1f, 0.95f, 0.7f, 0.9f * UiDraw.Alpha);
            UiKit.Scaled(glow, g * 0.75f, () => GUI.DrawTexture(glow, UiDraw.Glow));
            GUI.color = keepC;
            var star = UiKit.Particle("star_06");
            for (int i = 0; i < 10; i++)
            {
                float ang = i * 36f * Mathf.Deg2Rad, d = UiKit.EaseOutCubic(Mathf.Clamp01(o / 0.7f)) * (170f + (i % 3) * 40f);
                float alpha = 1f - Mathf.Clamp01((o - 0.5f) / 0.6f);
                if (alpha <= 0f) break;
                var p = new Vector2(center.x + Mathf.Cos(ang) * d, center.y + Mathf.Sin(ang) * d);
                UiDraw.Tex(new Rect(p.x - 22f, p.y - 22f, 44f, 44f), star, new Color(1f, 0.92f, 0.55f, alpha));
            }
            var chest = new Rect(center.x - 160f, center.y - 160f, 320f, 320f);
            UiKit.Scaled(chest, UiKit.Punch(openedAt, 0.35f, 1.18f), () => UiDraw.Tex(chest, UiKit.Icon("chest_open")));

            // 돌 돈 숫자
            double shown = chestCounter.Step(o > 0.35f ? chestCoins : 0, 0.15f, UiKit.Sfx.Coin);
            var line = new Rect(0, center.y + 175f, 720, 80);
            UiDraw.Tex(new Rect(250f, line.y + 10f, 60f, 60f), UiKit.Icon("coin"));
            UiDraw.ShadowLabel(new Rect(300f, line.y, 160f, 80f), "+" + UiDraw.Num(shown), 52, UiDraw.Gold, true, 5f);

            if (o > 0.9f)
            {
                var btn = new Rect(170f, h - UiKit.SafeBottom - 220f, 380f, 96f);
                bool hit = false;
                UiKit.Scaled(btn, UiKit.PopIn(openedAt + 0.9f, 0.25f, 1.12f),
                    () => hit = UiDraw.Button(btn, "받기", UiDraw.Green, UiDraw.GreenDark, 38));
                if (hit)
                {
                    IsChestOpen = false;
                    var cb = chestDone;
                    chestDone = null;
                    cb?.Invoke();
                }
            }
        }

        // ---------- 그리기 담당 ----------
        static Host host;

        static void EnsureHost()
        {
            if (host != null) return;
            var go = new GameObject("MissionUi");
            Object.DontDestroyOnLoad(go);
            host = go.AddComponent<Host>();
        }

        class Host : MonoBehaviour
        {
            void OnGUI()
            {
                GUI.depth = -500; // 게임 화면 위, 설정 창(-1000) 아래
                var keep = GUI.matrix;
                float h = UiDraw.Begin720();
                if (IsChestOpen)
                {
                    DrawChest(h);
                    var e = Event.current;
                    if (e.isMouse) e.Use(); // 상자 화면 뒤로 터치가 새지 않게
                }
                DrawToast(h);
                GUI.matrix = keep;
            }
        }
    }
}
