using UnityEngine;

namespace FlyManFly
{
    /// 설정 화면(OnGUI, 가로 720 기준 좌표). 다른 스크립트의 그리기 함수에 기대지 않는다.
    ///
    /// 창은 스스로 만든 전용 오브젝트가 맨 위에 그리고, 열려 있는 동안 터치를 모두 가져간다
    /// (OnGUI는 먼저 그린 버튼이 입력을 먼저 받으므로, Game.cs 안에서 그리면 뒤의 버튼이 눌린다).
    ///
    /// Game.cs에 붙이는 곳은 두 군데:
    ///   1) 조준 화면 오른쪽 위 등:   if (SettingsPanel.GearButton(new Rect(636, 18 + UiKit.SafeTop, 68, 68))) SettingsPanel.Open();
    ///      (GUI.matrix가 720 기준으로 맞춰진 상태에서 부른다)
    ///   2) 화면 터치로 당기기·발사하는 곳 맨 앞: if (SettingsPanel.BlocksTouch(Input.mousePosition)) return;
    ///      (창이 열려 있을 때, 톱니를 누를 때, 창을 닫은 직후 0.25초, 시작 화면·상자 화면이 떠 있을 때 true)
    public static partial class SettingsPanel
    {
        static Host host;
        static Rect gearScreen;
        static int gearFrame = -100;
        static float closedAt = -10f;
        static bool downOutside;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Spawn()
        {
            if (host != null) return;
            var go = new GameObject("SettingsPanel");
            Object.DontDestroyOnLoad(go);
            host = go.AddComponent<Host>();
        }

        /// 맨 위에 그리고(GUI.depth가 낮을수록 위, 입력도 먼저 받음), 열려 있으면 터치를 모두 소비한다.
        class Host : MonoBehaviour
        {
            void OnGUI()
            {
                GUI.depth = -1000;
                if (!IsOpen) return;
                var e = Event.current;
                // 안드로이드 뒤로 가기 = Escape
                if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape) { if (page != Page.Main) OpenPage(page == Page.License ? Page.Credits : Page.Main); else Close(); e.Use(); return; }
                Draw();
                if (IsOpen && (e.isMouse || e.type == EventType.ScrollWheel)) e.Use();
            }

            void OnApplicationPause(bool paused) { if (paused) GameSettings.Save(); }
            void OnApplicationQuit() => GameSettings.Save();
        }

        /// 게임 쪽 터치 처리를 막아야 하면 true. pointer는 Input.mousePosition(왼쪽 아래 원점, 화면 픽셀).
        public static bool BlocksTouch(Vector2 pointer)
        {
            if (IsOpen || Time.unscaledTime - closedAt < 0.25f) return true;
            if (LoadingScreen.IsShowing || MissionUi.IsChestOpen) return true; // 시작 화면·상자 화면
            if (Time.frameCount - gearFrame > 2) return false; // 톱니가 지금 화면에 없음
            return gearScreen.Contains(new Vector2(pointer.x, Screen.height - pointer.y));
        }

        public static bool IsOpen { get; private set; }
        public static string VersionText = "v" + Application.version;

        static float openedAt, savedTimeScale = 1f;
        static int dragging = -1; // 0 = 배경음악, 1 = 효과음

        // 위원회 색(UI/UX 사양)과 맞춘다
        static readonly Color Ink = Hex("592E12"), Cream = Hex("FFF4DC"), CreamDark = Hex("E9D3A8"),
            Teal = Hex("3DB3C7"), Off = Hex("CDBFA6"), Orange = Hex("E8751A"), Green = Hex("5CC740"),
            GreenDark = Hex("2F8A1E"), Dim = new Color(0.12f, 0.06f, 0.02f, 0.55f);

        public static void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            page = Page.Main;
            openedAt = Time.unscaledTime;
            savedTimeScale = Time.timeScale;
            Time.timeScale = 0f; // 비행 중에 열어도 멈춘다
            UiKit.Play(UiKit.Sfx.Open, 0.8f);
        }

        public static void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            dragging = -1;
            Time.timeScale = savedTimeScale;
            closedAt = Time.unscaledTime;
            GameSettings.Save();
            UiKit.Play(UiKit.Sfx.Close, 0.8f);
        }

        /// 톱니 버튼. 눌린 프레임에 true.
        public static bool GearButton(Rect r)
        {
            // 화면 좌표로 기억해 두었다가 BlocksTouch에서 쓴다(손가락 오차로 8px 여유)
            Vector3 a = GUI.matrix.MultiplyPoint3x4(new Vector3(r.xMin, r.yMin, 0f));
            Vector3 b = GUI.matrix.MultiplyPoint3x4(new Vector3(r.xMax, r.yMax, 0f));
            gearScreen = Rect.MinMaxRect(a.x - 8f, a.y - 8f, b.x + 8f, b.y + 8f);
            gearFrame = Time.frameCount;
            if (!UiKit.DrawIcon(r, "set_gear"))
            {
                Round(r, CreamDark, r.height * 0.5f);
                Label(r, "설정", 20, Ink, TextAnchor.MiddleCenter);
            }
            return Tap(r);
        }

        static void Draw()
        {
            var keepMatrix = GUI.matrix;
            var keepColor = GUI.color;
            float scale = Screen.width / 720f, h = Screen.height / scale;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            // 뒤를 어둡게: 바깥을 누르면 닫힌다
            GUI.color = Dim;
            GUI.DrawTexture(new Rect(0, 0, 720, h), Texture2D.whiteTexture);
            GUI.color = Color.white;

            const float W = 620f, H = 850f;
            float top = UiKit.SafeTop + 20f;
            var panel = new Rect((720 - W) * 0.5f, Mathf.Max(top, (h - H) * 0.5f), W, H);
            float pop = GameSettings.ReduceMotion ? 1f : UiKit.PopIn(openedAt, 0.22f, 1.04f);
            UiKit.Scaled(panel, pop, () => { if (page == Page.Main) DrawPanel(panel); else DrawCredits(panel); });

            // 패널 바깥을 눌렀다 뗐을 때만 닫기(안에서 누르고 밖에서 떼면 닫지 않음)
            var e = Event.current;
            if (e.type == EventType.MouseDown) downOutside = !panel.Contains(e.mousePosition);
            if (e.type == EventType.MouseUp && dragging < 0 && downOutside && !panel.Contains(e.mousePosition)) { downOutside = false; Close(); e.Use(); }

            GUI.matrix = keepMatrix;
            GUI.color = keepColor;
        }

        static void DrawPanel(Rect p)
        {
            float ts = GameSettings.TextScale;
            // 점토 카드: 아래 턱(두께) + 본판
            Round(new Rect(p.x, p.y + 10, p.width, p.height), CreamDark, 40);
            Round(p, Cream, 40);

            // 제목 + 닫기
            Label(new Rect(p.x, p.y + 26, p.width, 56), "설정", Mathf.RoundToInt(44 * ts), Ink, TextAnchor.MiddleCenter, true);
            var x = new Rect(p.xMax - 86, p.y + 22, 64, 64);
            Round(x, CreamDark, 32);
            Label(x, "X", 30, Ink, TextAnchor.MiddleCenter, true);
            if (Tap(x)) { Close(); return; }

            float left = p.x + 36, right = p.xMax - 36, y = p.y + 112;
            const float Row = 92f;

            SliderRow(0, ref y, left, right, "set_music", "배경음악", GameSettings.Bgm, GameSettings.BgmMuted, ts);
            SliderRow(1, ref y, left, right, "set_sound", "효과음", GameSettings.Sfx, GameSettings.SfxMuted, ts);

            Divider(left, right, y - 8);
            if (ToggleRow(ref y, left, right, "set_vibrate", "진동", GameSettings.Haptic, ts))
            {
                GameSettings.SetHaptic(!GameSettings.Haptic);
                if (GameSettings.Haptic) UiKit.HapticMedium();
            }

            // 프레임: 두 칸 고르기
            IconAndLabel(left, y, null, "화면 프레임", ts);
            var seg = new Rect(right - 300, y + 14, 300, 58);
            Round(seg, CreamDark, 29);
            bool is60 = GameSettings.TargetFps == 60;
            var a = new Rect(seg.x + 4, seg.y + 4, 144, 50);
            var b = new Rect(seg.x + 152, seg.y + 4, 144, 50);
            Round(is60 ? b : a, Teal, 25);
            Label(a, "절전 30", Mathf.RoundToInt(22 * ts), is60 ? Ink : Color.white, TextAnchor.MiddleCenter);
            Label(b, "부드럽게 60", Mathf.RoundToInt(22 * ts), is60 ? Color.white : Ink, TextAnchor.MiddleCenter);
            if (Tap(a) && is60) { GameSettings.SetFps(30); UiKit.Play(UiKit.Sfx.Click); }
            if (Tap(b) && !is60) { GameSettings.SetFps(60); UiKit.Play(UiKit.Sfx.Click); }
            y += Row;

            if (ToggleRow(ref y, left, right, null, "글자 크게", GameSettings.BigText, ts))
                GameSettings.SetBigText(!GameSettings.BigText);
            if (ToggleRow(ref y, left, right, null, "흔들림, 번쩍임 줄이기", GameSettings.ReduceMotion, ts))
                GameSettings.SetReduceMotion(!GameSettings.ReduceMotion);

            // 아래: 엄지가 닿는 곳에 큰 확인 버튼
            var reset = new Rect(left, p.yMax - 140, 190, 76);
            Round(new Rect(reset.x, reset.y + 6, reset.width, reset.height), Hex("B9A988"), 38);
            Round(reset, Off, 38);
            Label(reset, "처음 값으로", Mathf.RoundToInt(22 * ts), Ink, TextAnchor.MiddleCenter);
            if (Tap(reset)) { GameSettings.ResetDefaults(); UiKit.Play(UiKit.Sfx.Click); }

            var ok = new Rect(left + 206, p.yMax - 140, right - left - 206, 76);
            Round(new Rect(ok.x, ok.y + 6, ok.width, ok.height), GreenDark, 38);
            Round(ok, Green, 38);
            Label(ok, "확인", Mathf.RoundToInt(32 * ts), Color.white, TextAnchor.MiddleCenter, true);
            if (Tap(ok)) Close();

            Label(new Rect(p.x, p.yMax - 52, p.width - 36, 44), VersionText, 18, new Color(Ink.r, Ink.g, Ink.b, 0.5f), TextAnchor.MiddleRight);
            // 만든 사람들·라이선스·개인정보(출시 전 필수 정보). 손가락이 닿게 44px 높이
            var info = new Rect(left - 8, p.yMax - 54, 260, 46);
            Label(info, "만든 사람들, 라이선스", Mathf.RoundToInt(20 * ts), Teal, TextAnchor.MiddleLeft, true);
            Round(new Rect(info.x + 8, info.yMax - 10, 206 * ts, 3), new Color(Teal.r, Teal.g, Teal.b, 0.6f), 1.5f);
            if (Tap(info)) { OpenPage(Page.Credits); UiKit.Play(UiKit.Sfx.Click); }
        }

        static void SliderRow(int id, ref float y, float left, float right, string icon, string label, float value, bool muted, float ts)
        {
            // 아이콘을 누르면 소리 끄기/켜기(음량 값은 기억)
            var iconRect = new Rect(left, y + 14, 60, 60);
            IconAndLabel(left, y, icon, label, ts);
            if (muted) { GUI.color = new Color(1, 1, 1, 0.9f); Label(iconRect, "X", 40, Orange, TextAnchor.MiddleCenter, true); GUI.color = Color.white; }
            if (Tap(iconRect))
            {
                if (id == 0) GameSettings.ToggleBgmMute(); else GameSettings.ToggleSfxMute();
                UiKit.Play(UiKit.Sfx.Click);
            }

            var track = new Rect(right - 300, y + 36, 210, 18);
            float shown = muted ? 0f : value;
            // 손잡이 중심은 게이지 안쪽(양 끝에서 반지름만큼)만 오간다 → 0과 100에서도 게이지 밖으로 안 나간다
            const float KnobR = 22f;
            float travel = track.width - KnobR * 2f;
            float knobX = track.x + KnobR + travel * shown;
            Round(track, CreamDark, 9);
            if (shown > 0f) Round(new Rect(track.x, track.y, knobX - track.x, track.height), muted ? Off : Orange, 9);
            var knob = new Rect(knobX - KnobR, track.y - 13, KnobR * 2f, KnobR * 2f);
            Round(new Rect(knob.x, knob.y + 4, knob.width, knob.height), Hex("C95E12"), 22);
            Round(knob, Color.white, 22);
            Label(new Rect(right - 62, y + 26, 62, 38), Mathf.RoundToInt(shown * 100).ToString(), Mathf.RoundToInt(24 * ts), Ink, TextAnchor.MiddleRight, true);

            // 끌기: 손가락이 트랙 조금 밖에 있어도 잡히게 위아래 여유를 둔다
            var hit = new Rect(track.x - 24, y + 4, track.width + 48, 80);
            var e = Event.current;
            if (e.type == EventType.MouseDown && hit.Contains(e.mousePosition)) { dragging = id; e.Use(); }
            if (dragging == id && (e.type == EventType.MouseDown || e.type == EventType.MouseDrag || e.type == EventType.MouseUp))
            {
                float v = Mathf.Clamp01((e.mousePosition.x - track.x - KnobR) / travel);
                if (id == 0) GameSettings.SetBgm(v); else GameSettings.SetSfx(v);
                if (e.type == EventType.MouseUp)
                {
                    dragging = -1;
                    if (id == 1) UiKit.Play(UiKit.Sfx.Pop); // 효과음 크기를 바로 들려준다
                }
                e.Use();
            }
            y += 92f;
        }

        /// 켬/끔 알약. 눌린 프레임에 true.
        static bool ToggleRow(ref float y, float left, float right, string icon, string label, bool on, float ts)
        {
            IconAndLabel(left, y, icon, label, ts);
            var pill = new Rect(right - 120, y + 16, 120, 56);
            Round(pill, on ? Teal : Off, 28);
            var knob = new Rect(on ? pill.xMax - 52 : pill.x + 4, pill.y + 4, 48, 48);
            Round(knob, Color.white, 24);
            Label(new Rect(on ? pill.x + 10 : pill.x + 54, pill.y, 60, pill.height), on ? "켬" : "끔",
                Mathf.RoundToInt(22 * ts), on ? Color.white : Ink, TextAnchor.MiddleCenter, true);
            bool tapped = Tap(new Rect(left, y, right - left, 88));
            if (tapped) UiKit.Play(UiKit.Sfx.Click);
            y += 92f;
            return tapped;
        }

        static void IconAndLabel(float left, float y, string icon, string label, float ts)
        {
            float tx = left;
            if (icon != null)
            {
                if (!UiKit.DrawIcon(new Rect(left, y + 14, 60, 60), icon)) Round(new Rect(left + 6, y + 20, 48, 48), CreamDark, 24);
                tx = left + 74;
            }
            Label(new Rect(tx, y + 14, 330, 60), label, Mathf.RoundToInt(28 * ts), Ink, TextAnchor.MiddleLeft, true);
        }

        static void Divider(float left, float right, float y)
        {
            GUI.color = new Color(Ink.r, Ink.g, Ink.b, 0.12f);
            GUI.DrawTexture(new Rect(left, y, right - left, 3), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        // ---------- 그리기 도우미 ----------
        static GUIStyle style, bold;

        static void Label(Rect r, string text, int size, Color color, TextAnchor anchor, bool isTitle = false)
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { wordWrap = false, clipping = TextClipping.Overflow, richText = false };
                bold = new GUIStyle(style);
                UiKit.ApplyFont(style);
                UiKit.ApplyFont(bold, true);
            }
            var s = isTitle ? bold : style;
            s.fontSize = size;
            s.alignment = anchor;
            s.normal.textColor = color;
            GUI.Label(r, text, s);
        }

        /// 둥근 사각형. 반지름은 radius 픽셀(720 기준). Unity의 DrawTexture borderRadius 사용.
        static void Round(Rect r, Color c, float radius)
        {
            float b = Mathf.Min(radius, r.height * 0.5f, r.width * 0.5f);
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, c, Vector4.zero, b);
        }

        /// 이번 이벤트에서 r 안을 눌렀다 뗐으면 true(누를 때 소리는 부르는 쪽에서).
        static bool Tap(Rect r)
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

        static Rect pressed;

        static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString("#" + h, out var c);
            return c;
        }
    }
}
