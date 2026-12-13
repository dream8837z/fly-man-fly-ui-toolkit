using UnityEngine;

namespace FlyManFly
{
    /// 설정 창 안의 "만든 사람들, 라이선스" 쪽과 라이선스 전문 쪽.
    /// 글꼴(OFL 1.1)은 게임에 넣어 배포할 때 저작권 표시와 라이선스 전문을 사용자가 볼 수 있어야 해서 전문 보기를 둔다.
    ///
    /// 출시 전에 Game.cs 의 Awake 등에서 채운다(비워 두면 그 버튼이 나오지 않음):
    ///   SettingsPanel.PrivacyUrl = "https://…/privacy";   // 개인정보 처리방침(광고·분석 SDK를 넣으면 스토어 필수)
    ///   SettingsPanel.SupportUrl = "https://…";           // 문의하기
    ///   SettingsPanel.MadeBy = "만든 사람 이름";
    public static partial class SettingsPanel
    {
        public static string PrivacyUrl = "", SupportUrl = "", MadeBy = "";

        enum Page { Main, Credits, License }
        static Page page = Page.Main;
        static float pageAt, scroll, dragFrom = -1f, scrollFrom;
        static string licenseText;

        static void OpenPage(Page p)
        {
            page = p;
            pageAt = Time.unscaledTime;
            scroll = 0f;
            dragFrom = -1f;
        }

        static readonly string[,] Credits =
        {
            // 항목, 내용
            { "글꼴", "주아(Jua)\nCopyright 2018 The Jua Project Authors\nSIL Open Font License 1.1" },
            { "", "검은고딕(Black Han Sans)\nCopyright 2015 The Black Han Sans Project Authors\nSIL Open Font License 1.1" },
            { "효과음, 파티클", "Kenney (www.kenney.nl)\nCC0 1.0" },
            { "만든 도구", "Unity, Blender" },
        };

        static void DrawCredits(Rect p)
        {
            float ts = GameSettings.TextScale;
            Round(new Rect(p.x, p.y + 10, p.width, p.height), CreamDark, 40);
            Round(p, Cream, 40);
            Label(new Rect(p.x, p.y + 26, p.width, 56), page == Page.Credits ? "만든 사람들" : "라이선스 전문",
                Mathf.RoundToInt(40 * ts), Ink, TextAnchor.MiddleCenter, true);
            var x = new Rect(p.xMax - 86, p.y + 22, 64, 64);
            Round(x, CreamDark, 32);
            Label(x, "X", 30, Ink, TextAnchor.MiddleCenter, true);
            if (Tap(x)) { Close(); return; }

            float left = p.x + 40, right = p.xMax - 40;
            var body = new Rect(left, p.y + 104, right - left, p.height - 104 - 150);

            if (page == Page.Credits) DrawCreditList(body, ts);
            else DrawLicense(body, ts);

            // 아래 버튼: 개인정보·문의(있을 때) + 뒤로
            float by = p.yMax - 140;
            var back = new Rect(left, by, 170, 76);
            Round(new Rect(back.x, back.y + 6, back.width, back.height), Hex("B9A988"), 38);
            Round(back, Off, 38);
            Label(back, "뒤로", Mathf.RoundToInt(26 * ts), Ink, TextAnchor.MiddleCenter, true);
            if (Tap(back)) { OpenPage(page == Page.License ? Page.Credits : Page.Main); UiKit.Play(UiKit.Sfx.Click); }

            if (page != Page.Credits) return;
            float bx = left + 186, bw = right - bx;
            bool hasPrivacy = !string.IsNullOrEmpty(PrivacyUrl), hasSupport = !string.IsNullOrEmpty(SupportUrl);
            var lic = new Rect(bx, by, bw, 76);
            if (hasPrivacy || hasSupport) lic = new Rect(bx, by - 92, bw, 76);
            if (Button(lic, "라이선스 전문", Teal, Hex("2D8C9C"), ts)) OpenPage(Page.License);
            if (hasPrivacy && hasSupport)
            {
                float half = (bw - 12) * 0.5f;
                if (Button(new Rect(bx, by, half, 76), "개인정보", Green, GreenDark, ts)) Application.OpenURL(PrivacyUrl);
                if (Button(new Rect(bx + half + 12, by, half, 76), "문의하기", Green, GreenDark, ts)) Application.OpenURL(SupportUrl);
            }
            else if (hasPrivacy) { if (Button(new Rect(bx, by, bw, 76), "개인정보 처리방침", Green, GreenDark, ts)) Application.OpenURL(PrivacyUrl); }
            else if (hasSupport) { if (Button(new Rect(bx, by, bw, 76), "문의하기", Green, GreenDark, ts)) Application.OpenURL(SupportUrl); }
        }

        static bool Button(Rect r, string text, Color top, Color under, float ts)
        {
            Round(new Rect(r.x, r.y + 6, r.width, r.height), under, 38);
            Round(r, top, 38);
            Label(r, text, Mathf.RoundToInt(24 * ts), Color.white, TextAnchor.MiddleCenter, true);
            if (!Tap(r)) return false;
            UiKit.Play(UiKit.Sfx.Click);
            return true;
        }

        static void DrawCreditList(Rect body, float ts)
        {
            float y = body.y;
            var faded = new Color(Ink.r, Ink.g, Ink.b, 0.7f);
            string game = Application.productName + (string.IsNullOrEmpty(MadeBy) ? "" : "\n" + MadeBy);
            Label(new Rect(body.x, y, body.width, 34), "게임", Mathf.RoundToInt(22 * ts), Teal, TextAnchor.MiddleLeft, true);
            y += 34;
            y += Para(new Rect(body.x, y, body.width, 0), game, ts, Ink) + 10;
            for (int i = 0; i < Credits.GetLength(0); i++)
            {
                if (Credits[i, 0].Length > 0)
                {
                    Label(new Rect(body.x, y, body.width, 34), Credits[i, 0], Mathf.RoundToInt(22 * ts), Teal, TextAnchor.MiddleLeft, true);
                    y += 34;
                }
                y += Para(new Rect(body.x, y, body.width, 0), Credits[i, 1], ts, faded) + 10;
            }
        }

        /// 여러 줄 글. 쓴 높이를 돌려준다.
        static float Para(Rect r, string text, float ts, Color c)
        {
            int size = Mathf.RoundToInt(20 * ts);
            float lineH = size * 1.3f;
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
                Label(new Rect(r.x, r.y + i * lineH, r.width, lineH), lines[i], size, c, TextAnchor.MiddleLeft);
            return lines.Length * lineH;
        }

        static GUIStyle wrap;

        /// 두 글꼴의 OFL 전문(Resources/Fonts/OFL-*.txt). 손가락으로 끌어 올리고 내린다.
        static void DrawLicense(Rect body, float ts)
        {
            if (licenseText == null)
            {
                var sb = new System.Text.StringBuilder();
                foreach (var n in new[] { "Fonts/OFL-Jua", "Fonts/OFL-BlackHanSans", "Sfx/License-Kenney" })
                {
                    var t = Resources.Load<TextAsset>(n);
                    if (t != null) sb.Append(t.text.Trim()).Append("\n\n----------\n\n");
                }
                licenseText = sb.ToString();
            }
            if (wrap == null)
            {
                wrap = new GUIStyle(GUI.skin.label) { wordWrap = true, richText = false, alignment = TextAnchor.UpperLeft };
                wrap.normal.textColor = Ink;
            }
            wrap.fontSize = Mathf.RoundToInt(17 * ts);
            var content = new GUIContent(licenseText);
            float full = wrap.CalcHeight(content, body.width - 24);
            float max = Mathf.Max(0f, full - body.height);

            // 끌어서 넘기기(OnGUI 는 손가락 스크롤을 스스로 하지 않음)
            var e = Event.current;
            if (e.type == EventType.MouseDown && body.Contains(e.mousePosition)) { dragFrom = e.mousePosition.y; scrollFrom = scroll; e.Use(); }
            else if (e.type == EventType.MouseDrag && dragFrom >= 0f) { scroll = scrollFrom - (e.mousePosition.y - dragFrom); e.Use(); }
            else if (e.type == EventType.MouseUp && dragFrom >= 0f) { dragFrom = -1f; e.Use(); }
            else if (e.type == EventType.ScrollWheel && body.Contains(e.mousePosition)) { scroll += e.delta.y * 30f; e.Use(); }
            scroll = Mathf.Clamp(scroll, 0f, max);

            Round(body, new Color(1f, 1f, 1f, 0.55f), 20f);
            GUI.BeginGroup(new Rect(body.x + 12, body.y + 10, body.width - 24, body.height - 20));
            GUI.Label(new Rect(0, -scroll, body.width - 24, full), content, wrap);
            GUI.EndGroup();

            // 위치 막대
            if (max > 0f)
            {
                float barH = Mathf.Max(40f, body.height * body.height / full);
                float barY = body.y + (body.height - barH) * (scroll / max);
                Round(new Rect(body.xMax - 8, barY, 5, barH), new Color(Ink.r, Ink.g, Ink.b, 0.35f), 2.5f);
            }
        }
    }
}
