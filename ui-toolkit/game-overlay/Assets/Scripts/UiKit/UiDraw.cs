using UnityEngine;

namespace FlyManFly
{
    /// 새 화면(시작 화면, 미션 카드, 상자)이 같이 쓰는 그림 도우미와 색.
    /// 좌표는 모두 가로 720 기준이다(Begin720 으로 맞춘다).
    public static class UiDraw
    {
        // 위원회 색(UI/UX 사양)
        public static readonly Color Ink = Hex("592E12"), Cream = Hex("FFF4DC"), CreamDark = Hex("E9D3A8"),
            Teal = Hex("3DB3C7"), TealDark = Hex("2D8C9C"), Off = Hex("CDBFA6"), Orange = Hex("E8751A"),
            OrangeDark = Hex("C95E12"), Green = Hex("5CC740"), GreenDark = Hex("2F8A1E"), Sky = Hex("4FB3E8"),
            Gold = Hex("F2C14E"), Stone = Hex("B9AD96"), StoneDark = Hex("857A66"),
            Dim = new Color(0.12f, 0.06f, 0.02f, 0.55f);

        /// 모든 그리기에 곱해지는 투명도(화면 전체를 서서히 지울 때).
        public static float Alpha = 1f;

        /// GUI.matrix 를 가로 720 기준으로 맞추고, 화면 높이(720 기준 단위)를 돌려준다.
        public static float Begin720()
        {
            float scale = Screen.width / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            return Screen.height / scale;
        }

        public static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString("#" + h, out var c);
            return c;
        }

        static Color A(Color c) { c.a *= Alpha; return c; }

        public static void Round(Rect r, Color c, float radius)
        {
            float b = Mathf.Min(radius, r.height * 0.5f, r.width * 0.5f);
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, A(c), Vector4.zero, b);
        }

        /// 아래쪽에 진한 색 띠를 깔아 점토처럼 두께가 보이는 버튼·카드 바탕.
        public static void Slab(Rect r, Color top, Color under, float radius, float depth = 6f)
        {
            Round(new Rect(r.x, r.y + depth, r.width, r.height), under, radius);
            Round(r, top, radius);
        }

        public static void Fill(Rect r, Color c)
        {
            var keep = GUI.color;
            GUI.color = A(c);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = keep;
        }

        public static void Tex(Rect r, Texture t, Color tint)
        {
            if (t == null) return;
            var keep = GUI.color;
            GUI.color = A(tint);
            GUI.DrawTexture(r, t, ScaleMode.ScaleToFit, true);
            GUI.color = keep;
        }

        public static void Tex(Rect r, Texture t) => Tex(r, t, Color.white);

        /// 중심 기준 회전·크기를 준 그림.
        public static void TexRotated(Rect r, Texture t, float degrees, float scale = 1f)
        {
            if (t == null) return;
            var keep = GUI.matrix;
            GUIUtility.RotateAroundPivot(degrees, r.center);
            UiKit.Scaled(r, scale, () => Tex(r, t));
            GUI.matrix = keep;
        }

        static GUIStyle body, title;

        public static void Label(Rect r, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleCenter,
            bool isTitle = false)
        {
            if (body == null)
            {
                body = new GUIStyle(GUI.skin.label) { wordWrap = false, clipping = TextClipping.Overflow, richText = false };
                title = new GUIStyle(body);
                UiKit.ApplyFont(body);
                UiKit.ApplyFont(title, true);
            }
            var s = isTitle ? title : body;
            s.fontSize = Mathf.RoundToInt(size * GameSettings.TextScale);
            s.alignment = anchor;
            s.normal.textColor = A(color);
            GUI.Label(r, text, s);
        }

        /// 잉크색 그림자를 아래에 깐 글자(하늘·그림 위에 올리는 글자용).
        public static void ShadowLabel(Rect r, string text, int size, Color color, bool isTitle = true, float offset = 4f)
        {
            Label(new Rect(r.x, r.y + offset, r.width, r.height), text, size, Ink, TextAnchor.MiddleCenter, isTitle);
            Label(r, text, size, color, TextAnchor.MiddleCenter, isTitle);
        }

        static Rect pressed;

        /// 손을 뗀 프레임에 true. 누른 자리와 뗀 자리가 모두 r 안이어야 한다.
        public static bool Tap(Rect r)
        {
            var e = Event.current;
            if (e.type == EventType.MouseDown && r.Contains(e.mousePosition)) { pressed = r; e.Use(); return false; }
            if (e.type == EventType.MouseUp && pressed == r)
            {
                pressed = Rect.zero;
                if (r.Contains(e.mousePosition)) { e.Use(); return true; }
            }
            return false;
        }

        /// 두께 있는 둥근 버튼. 눌린 동안 내려앉는다. 손을 뗀 프레임에 true(나무 소리·약한 진동 포함).
        public static bool Button(Rect r, string text, Color top, Color under, int size = 30, Color? textColor = null)
        {
            bool down = pressed == r && Input.GetMouseButton(0);
            var shown = down ? new Rect(r.x, r.y + 4f, r.width, r.height) : r;
            Slab(shown, top, under, r.height * 0.5f, down ? 2f : 6f);
            Label(shown, text, size, textColor ?? Color.white, TextAnchor.MiddleCenter, true);
            if (!Tap(r)) return false;
            UiKit.Play(UiKit.Sfx.Click, 0.8f);
            UiKit.HapticLight();
            return true;
        }

        /// 둥근 진행 막대. 0..1
        public static void Bar(Rect r, float t, Color back, Color fill)
        {
            Round(r, back, r.height * 0.5f);
            t = Mathf.Clamp01(t);
            if (t <= 0f) return;
            float w = Mathf.Max(r.height, r.width * t); // 아주 작아도 동그랗게 보이게
            Round(new Rect(r.x, r.y, w, r.height), fill, r.height * 0.5f);
        }

        static Texture2D glow, rays;

        /// 가운데가 밝고 가장자리로 사라지는 둥근 빛(흰색, 색은 GUI.color 로).
        public static Texture2D Glow => glow ? glow : glow = MakeRadial(false);

        /// 가운데에서 뻗는 햇살 12줄(흰색).
        public static Texture2D Rays => rays ? rays : rays = MakeRadial(true);

        static Texture2D MakeRadial(bool withRays)
        {
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                a *= a;
                if (withRays)
                {
                    float ang = Mathf.Atan2(dy, dx);
                    float ray = Mathf.Clamp01((Mathf.Cos(ang * 12f) - 0.35f) / 0.65f); // 12줄, 가장자리는 부드럽게
                    a = Mathf.Clamp01(1f - d) * ray;
                }
                px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        /// 1,234 처럼 쉼표를 넣은 숫자.
        public static string Num(double v) => ((long)System.Math.Round(v)).ToString("#,0");
    }
}
