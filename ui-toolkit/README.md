# 게임 UI 툴킷 — "Fly, Man, Fly" 트렌드 판정 · 재료 · 설정 화면

조사일 2026-12-13. 순서는 **① 장르·트렌드 확인 → ② 우리 게임에 맞는지 판정 → ③ 맞는 것만 받기·만들기**입니다.
첫 버전은 라이선스만 보고 재료를 골랐는데, 이번에 이 순서로 다시 판정해서 맞지 않는 것은 뺐습니다.

## 1. 트렌드 조사 결과 (근거)

| # | 트렌드 | 근거(출처) | 우리 게임 현재 상태 |
|---|---|---|---|
| T1 | **하이브리드 캐주얼이 기본형**: 쉬운 핵심 조작 + 업그레이드·수집·목표 같은 메타 | AppFollow "Mobile Gaming Trends 2026", Game Growth Advisor(2026-04), galaxy4games | ✅ 이미 맞음: 던지기 + 업그레이드·탈것 시대·미션·상자 |
| T2 | **10초 안에 재미**, 첫 성공까지 시간 줄이기, 메타는 5판 안에 보여 주기 | Game Growth Advisor, WANDR "Game UI Design Trends 2026" | 🟡 미션이 Lv 8에 열림. 몇 판째에 열리는지 측정 필요 |
| T3 | **엄지 위주 배치**: 주 버튼은 화면 아래쪽 | 10turtle "Mobile Game UI Design Trends for 2026", Burrito Bison 상점(왼→오른쪽 한 번에 쓸어 진행) | 🟡 조준 화면 미션 카드가 위쪽. 설정 화면은 확인 버튼을 아래에 둠 |
| T4 | **플레이 중 HUD는 최소로**, 필요할 때만 보이기 | 10turtle(적응형 HUD), WANDR("플레이 중 화면은 장식할 여유가 없다") | ✅ 위원회 사양(비행 중 진행 원 3개만)과 같은 방향 |
| T5 | **목적 있는 짧은 움직임, 성능 예산 지키기** | 10turtle "Motion with a performance budget", Royal Match 분석(모든 요소가 즉시 반응) | ✅ UiKit의 팝·펀치(0.2~0.3초). 흔들림 줄이기 옵션 추가 |
| T6 | **기본 접근성은 필수**: 음량 따로 조절, 글자 크기, 색만으로 뜻 전달 금지, 설정 저장 | Game Accessibility Guidelines 기본 단계, WANDR(스토어가 접근성 표시) | ❌ → 이번에 설정 화면으로 해결 |
| T7 | **설정 화면 표준 구성**: 음악·효과음·진동 + (언어·약관·고객지원) | Squad Busters 설정(음악/효과음/진동/언어/기타) | ❌ → 이번에 추가. 언어·약관은 출시 전에 |
| T8 | **프레임 선택**: 60Hz 화면은 60 또는 30. 30은 배터리 절약 | Android 개발자 문서 "FPS throttling" | ❌ → 추가. Unity 모바일 기본은 30fps라서 60은 직접 지정해야 함 |
| T9 | **시각 스타일은 유행이 돌고, 일관성이 더 중요**: 버튼 색 = 행동 종류(예: 빨강=이동, 파랑=코인 사용) | WANDR("스타일은 페인트 색"), Burrito Bison UI 설계기 | 🟡 위원회 색 규칙 있음(청록=레벨, 초록=완료, 주황=목표). 버튼 색 규칙은 아직 없음 |
| T10 | **테마를 UI 재질로**: Burrito Bison은 멕시코 거리 색·흙 질감, 낡은 종이 팝업 | Burrito Bison UI 설계기 | 🟡 점토 카드는 맞음. 원시 시대(돌·나무·가죽) 느낌은 약함 |

장르 레퍼런스: **Burrito Bison: Launcha Libre**(같은 "발사→거리→업그레이드" 장르)는 상점·결과·미션·설정 화면을 따로 두고, 가장 복잡한 상점 화면부터 설계했습니다. **Learn to Fly** 시리즈도 같은 구조입니다.

## 2. 받은 재료 판정 — "우리 게임에 맞나?"

| 재료 | 판정 | 이유 | 조치 |
|---|---|---|---|
| 점토 미션 아이콘 7종 | ✅ 맞음 | 기존 아이콘이 점토 3D이고, 상위 캐주얼의 입체 아이콘 경향(T9)과도 맞음 | 유지 |
| 설정 아이콘 4종(돌 톱니·음표·스피커·진동) | ✅ 맞음 | 톱니를 돌바퀴로 만들어 원시 시대 테마(T10)를 넣음 | **새로 만듦** |
| 폰트 Jua·Black Han Sans | 🟡 대체로 맞음 | 둥근 캐주얼 + 굵은 숫자. **`·` `●` `○` 기호가 없음** | 유지. 화면 문구에 `·` 쓰지 않기, 점은 `DotProgress`로 그림 |
| Kenney 효과음: 충격음(나무·흙·부드러운 몸·주먹), 발소리(풀), 피치카토 징글 | 🟡 맞을 가능성 높음 | 이름상 나무·흙 등 자연 소리. **들어 보지 못함** | 유지, PC에서 청취 확인 |
| Kenney 효과음: glitch·maximize·switch·glass 등 | ❌ 안 맞음 | 전자음·운영체제 소리라 원시 시대·점토 톤과 충돌 | **뺌** (133개 → 41개) |
| Kenney 파티클(별·흙·연기) | 🟡 보통 | 평면 그림이라 점토 장면 위에서 튈 수 있음 | 유지, 화면에서 확인 후 결정 |
| PrimeTween | ❌ 지금은 불필요 | OnGUI 구조에서는 쓸 곳이 거의 없음. UGUI로 옮길 때 다시 검토 | 추천에서 뺌(`apply.ps1 -WithPrimeTween` 옵션만 남김) |
| 에셋 스토어 UI 키트(유료 $29.99~$39.99 등) | ❌ | UGUI 프리팹이라 OnGUI에 안 붙고, 평면 스타일이 점토와 충돌 | 받지 않음 |
| BGM | ⏸ 보류 | 들어 보지 않은 곡을 넣으면 효과음과 같은 실수가 됨 | 아래 후보만 정리 |

**BGM 후보** (OpenGameArt, CC0 = 출처 표기 없이 상업 사용 가능, 제목만 보고 고름, 모두 청취 전):
Tribal Hangout · Bamboo Blitz · Your Average Jungle Day · Tribal(Of Far Different Nature) · Krakatoa
→ `https://opengameart.org/content/` 뒤에 `tribal-hangout`, `bamboo-blitz`, `your-average-jungle-day`, `tribal`, `krakatoa`.
들어 보고 고르면 `Resources/Bgm/`에 넣고 `UiKit.PlayBgm("파일이름")` 한 줄이면 재생됩니다.

## 3. 설정 화면

![설정 720x1280](preview/settings_1280.png)

| 항목 | 동작 | 기본값 | 근거 |
|---|---|---|---|
| 배경음악 | 끌어서 0~100, 아이콘을 누르면 끄기/켜기(음량 기억) | 70 | T6, T7 |
| 효과음 | 같음. 손을 떼면 그 크기로 소리를 들려줌 | 100 | T6, T7 |
| 진동 | 켬/끔. 켤 때 한 번 진동 | 켬 | T7 |
| 화면 프레임 | 절전 30 / 부드럽게 60 → `Application.targetFrameRate` | 60 | T8 |
| 글자 크게 | 글자 1.15배 (`GameSettings.TextScale`) | 끔 | T6 |
| 흔들림, 번쩍임 줄이기 | 흔들림·섬광을 0.25배 (`GameSettings.MotionScale`), 패널 팝 생략 | 끔 | T5, T6 |
| 처음 값으로 / 확인 | 확인은 엄지가 닿는 아래쪽 큰 초록 버튼. 패널 밖을 눌러도 닫힘 | — | T3 |

- 설정은 게임이 시작될 때 자동으로 불러와 적용됩니다(`RuntimeInitializeOnLoadMethod`). 씬에 아무것도 붙이지 않아도 됩니다.
- 설정 창이 열려 있는 동안 게임 시간이 멈추고(`Time.timeScale = 0`), 닫으면 원래 값으로 돌아갑니다. 닫을 때, 앱이 백그라운드로 갈 때, 종료할 때 저장합니다.
- 창은 UiKit이 스스로 만든 오브젝트가 **맨 위(`GUI.depth = -1000`)** 에 그리고, 열려 있는 동안 터치를 모두 가져갑니다. 그래서 창 뒤의 게임 버튼이 같이 눌리지 않습니다.
- 안드로이드 뒤로 가기 키로 닫힙니다. 노치·상태바 높이(`UiKit.SafeTop`)만큼 내려서 그립니다.
- 1080 화면 + 글자 크게: `preview/settings_1080_bigtext.png` — 넘치는 곳 없음.

### Game.cs에 붙이는 두 줄 (지금 코드는 건드리지 않음)

```csharp
// 1) 조준 화면 오른쪽 위(720 기준 GUI.matrix 상태에서). 노치만큼 내림
if (SettingsPanel.GearButton(new Rect(636, 18 + UiKit.SafeTop, 68, 68))) SettingsPanel.Open();

// 2) 화면 터치로 당기기·발사하는 곳 맨 앞
//    (창이 열려 있을 때, 톱니를 누르는 손가락, 창을 닫은 직후 0.25초 → 게임 입력 무시)
if (SettingsPanel.BlocksTouch(Input.mousePosition)) return;
```

주의: 자동 데모·배속처럼 게임이 **매 프레임 `Time.timeScale`을 직접 넣는 코드**가 있으면 창을 열어도 게임이 멈추지 않습니다. 그런 곳은 `if (!SettingsPanel.IsOpen)` 안으로 넣어 주세요.

추가로 반영할 곳(선택):
- 글자 크기: `Text(rect, str, size, ...)` 안에서 `size = Mathf.RoundToInt(size * GameSettings.TextScale)`
- 흔들림·섬광: 카메라 흔들림 세기와 섬광 알파에 `* GameSettings.MotionScale`
- 오른쪽 위에 이미 다른 칩이 있으면 톱니 위치는 화면을 보고 정합니다.

## 3-2. 시작(로딩) 화면 — `LoadingScreen.cs`

![시작 화면 · 미션 · 상자 시안](preview/screens.png)

왼쪽부터 불러오는 중, 눌러서 시작, 미션 카드와 완료 알림, 상자 열기입니다. 코드와 같은 좌표로 그린 시안입니다.

- **붙일 코드 없음.** 앱이 켜지면 씬보다 먼저 스스로 나타납니다(`RuntimeInitializeOnLoadMethod`).
- 순서:
  1. 하늘·구름·언덕 위로 원시인이 날아 들어오고, 제목 돌판이 튀어나옵니다.
  2. 아이콘·글꼴·효과음·파티클을 미리 불러옵니다. 진행 막대에서 돌 돈이 굴러갑니다.
  3. "눌러서 시작!"을 누르면 징글이 울리고 0.35초 동안 사라집니다.
- 떠 있는 동안 게임 시간은 멈추고(`timeScale 0`), 터치는 뒤로 새지 않습니다(`BlocksTouch`가 true).
- 그림 5장은 `blender/title_art.py`로 만든 점토 그림입니다: 제목, 원시인, 언덕, 구름, 그리고 돌 돈·열린 상자 아이콘.
- 고칠 수 있는 값(Game.cs의 `Awake`에서):

| 값 | 기본 | 설명 |
|---|---|---|
| `LoadingScreen.TapToStart` | true | false면 다 불러오는 즉시 닫힘(T1 10초 안 재미) |
| `LoadingScreen.Tips` | 예시 4줄 | **게임 규칙에 맞게 고칠 것** — 지금 문장은 추측입니다 |
| `LoadingScreen.ExtraProgress` | 없음 | 게임 쪽 준비 진행(0..1)을 막대에 합침 |
| `LoadingScreen.Closed` | 없음 | 닫힌 뒤 할 일(첫 BGM, 튜토리얼 등) |
| `LoadingScreen.TitleBgm` | "title" | `Resources/Bgm/title`을 넣으면 시작 화면에서 재생 |

- Unity 자체 시작 로고: Edit › Project Settings › Player › Splash Image에서 **Show Splash Screen**을 끄면 바로 이 화면이 나옵니다.
  - Unity 6부터 Personal 요금제도 끌 수 있다고 알려져 있습니다(미확인: PC의 Unity 6000.7에서 메뉴를 확인해 주세요).
  - 안드로이드는 앱을 켤 때 검은 화면이 잠깐 보일 수 있습니다. 같은 화면의 배경색(Background Color)을 하늘색 `#4FB3E8`로 바꾸면 덜 튑니다.

## 3-3. 효과음 연결 — `GameSfx.cs`

게임에 효과음이 없으니, 한 판 흐름마다 **한 줄씩** 부르면 되게 묶었습니다. 소리 세기·높이·간격·진동은 `GameSfx` 안에서 맞춥니다. 설정 화면의 효과음 음량·음소거·진동을 자동으로 따릅니다.

| 언제 (Game.cs) | 부를 것 | 들리는 것 |
|---|---|---|
| 당기는 동안 매 프레임 | `GameSfx.AimPull(힘 0..1)` | 10%마다 '틱', 갈수록 높게. 30%마다 약한 진동 |
| 초록(완벽) 칸에 들어간 순간 | `GameSfx.AimSweetSpot()` | '퐁' + 진동 |
| 손을 떼 발사 | `GameSfx.Launch(힘)` | 새총 줄 튕김. 셀수록 낮고 굵게 + 진동 |
| 나는 동안 매 프레임 | `GameSfx.Flight(속도 0..1)` | 바람 소리(파일 없이 코드로 만듦)가 속도 따라 커짐. 안 부르면 0.2초 안에 사라짐 |
| 무언가에 튕김 | `GameSfx.Bounce(충격 0..1)` | 나무판 소리 |
| 땅에 떨어짐 | `GameSfx.Land(충격)` | 털썩. 세게 떨어지면 '쿵'을 겹치고 강한 진동 |
| 구르는 동안 매 프레임 | `GameSfx.Rolling(속도)` | 풀 밟는 소리, 빠를수록 촘촘하게(초당 최대 9번) |
| 구르며 버둥 탭 | `GameSfx.Flail()` | 짧은 '퍽' |
| 멈춤 | `GameSfx.RunEnd()` | 바람 끄기 + 마무리 소리 |
| 정산 코인·신기록·레벨 업 | `GameSfx.Coin()` / `NewRecord()` / `LevelUp()` | 종 '띵' / 징글 / 징글 |
| 업그레이드 구매·돈 부족 | `GameSfx.Upgrade()` / `NotEnough()` | 큰 '띵' / 낮은 오류음 |
| 게임의 기존 버튼 | `GameSfx.Button()` | 나무 두드림 + 약한 진동 |

- 값 인자는 게임 쪽 최댓값으로 나눠 0..1로 넘깁니다. 예: `GameSfx.Flight(rb.velocity.magnitude / maxSpeed)`.
- 어느 줄에 넣을지는 Game.cs를 봐야 정확합니다(지금 이 세션에서는 못 봄). PC 폴더를 연결해 주시면 제가 넣겠습니다.

## 3-4. 미션 카드 · 완료 알림 · 상자 — `MissionUi.cs`

```csharp
// 카드(가로 720 기준 GUI.matrix 상태에서). 완료·미수령이면 "받기" 버튼이 나오고 누르면 true
var v = new MissionView { Icon = "m_roll", Title = "한 번에 580m 구르기", Current = 580, Goal = 580, Unit = "m", Reward = 120, Done = true };
if (MissionUi.Card(new Rect(40, y, 640, 132), v)) MissionUi.OpenChest(120, () => coins += 120);

// 미션을 끝낸 순간(게임 중 어디서든 한 번): 위에서 내려오는 알림 + 소리·진동
MissionUi.Toast("m_roll", "미션 완료!", "한 번에 580m 구르기");
```

- 카드는 세 가지 상태를 가집니다: 진행 중(청록 막대 + 보상 돌 돈), 완료(초록 테두리 + 체크 + "받기" 버튼), 받음(흐리게 + "받음").
  - 완료는 색만이 아니라 체크와 버튼 글자로도 알립니다(T6 접근성).
- 상자 화면 순서: 0.9초 흔들림(나무 소리 3번) → 열림(징글, 햇살, 반짝이) → 숫자가 올라감 → "받기".
  - 떠 있는 동안 게임 터치를 막습니다.

## 3-5. 가져오기 자동 설정 — `Editor/UiKitImport.cs`

아이콘·제목 그림은 압축 없음, 밉맵 끔, 투명 처리로 자동 설정되어 작게 그려도 또렷합니다. 효과음은 모노·미리 풀기, BGM은 스트리밍으로 설정됩니다. 예전에 넣은 파일은 해당 폴더를 오른쪽 클릭 › Reimport 하면 적용됩니다.

## 3-6. 만든 사람들 · 라이선스 · 개인정보 — 설정 창 안

![만든 사람들 · 라이선스 전문 · 첫 판 안내](preview/credits_hint.png)

- 설정 창 왼쪽 아래 **"만든 사람들, 라이선스"** 를 누르면 같은 창 안에서 쪽이 바뀝니다. 붙일 코드는 없습니다.
  - 글꼴 2종과 Kenney의 저작권 표시가 나옵니다.
  - **"라이선스 전문"** 은 OFL 원문을 손가락으로 끌어 읽는 화면입니다. 글꼴을 게임에 넣어 배포할 때는 저작권 표시와 라이선스 전문을 사용자가 볼 수 있어야 해서 넣었습니다.
  - 안드로이드 뒤로 가기는 한 쪽씩 돌아갑니다.
- 출시 전에 채울 값(Game.cs의 `Awake`). 비워 두면 그 버튼이 나오지 않습니다:
  ```csharp
  SettingsPanel.PrivacyUrl = "https://…/privacy";  // 개인정보 처리방침
  SettingsPanel.SupportUrl = "https://…";          // 문의하기
  SettingsPanel.MadeBy = "만든 사람 이름";
  ```
- 설정 창 높이가 820에서 850으로 늘었습니다. 720×1080 + 글자 크게에서도 넘치지 않습니다(시안 확인).

## 3-7. 첫 판 손가락 안내 — `TutorialHint.cs`

처음 2판 동안만 점토 손가락이 조작을 보여 줍니다(T1: 10초 안에 조작을 알게). Game.cs의 OnGUI에서 720 기준 상태로 부릅니다.

```csharp
// 조준 화면: 손가락이 눌러서 아래로 끄는 동작을 되풀이(좌표는 게임 화면에 맞게)
if (TutorialHint.Want("aim")) TutorialHint.Drag(new Vector2(360, 900), new Vector2(360, 1080), "아래로 끌었다가 놓으면 날아가요!");
// 발사한 순간
TutorialHint.Done("aim");
// 구르는 동안 / 처음 버둥 탭
if (TutorialHint.Want("flail")) TutorialHint.Tap(new Vector2(360, 900), "톡톡 누르면 더 굴러가요!");
TutorialHint.Done("flail");
```

- 문장과 끄는 방향은 **추측입니다.** 실제 조작(당기는 방향, 버둥 방식)에 맞게 고쳐 주세요.
- `Done`이 2번 불리면 다시 나오지 않습니다(`TutorialHint.TimesToShow`). 다시 보이게 하려면 `TutorialHint.ResetAll()`.

## 4. 폴더 구조

```
ui-toolkit/
  README.md                ← 이 문서
  apply.ps1                ← PC에서 한 번 실행하면 게임 Assets로 복사(덮어쓰기 없음)
  blender/clay_icons.py    ← 점토 아이콘 11종 렌더(Blender 5.3 / bpy 5.3.1)
  blender/title_art.py     ← 시작 화면 그림 4장 + 돌 돈·열린 상자 아이콘
  tools/settings_mockup.py ← 설정 화면 시안(코드와 같은 좌표·색·글꼴)
  tools/screens_mockup.py  ← 시작 화면·미션·상자 시안
  preview/                 ← icons, fonts, settings_*, screens.png, start_1280.png, credits_hint.png
  game-overlay/Assets/     ← 게임의 Assets 폴더에 그대로 겹쳐 넣는 내용 (132개, 6.1MB)
    Resources/Icons/     check, m_far, m_roll, m_high, m_tap, m_perfect, chest, chest_open, coin, finger, set_gear, set_music, set_sound, set_vibrate
    Resources/Title/     title_logo, title_man, title_ground, title_cloud
    Resources/Fonts/     Jua-Regular.ttf, BlackHanSans-Regular.ttf (+ OFL)
    Resources/Sfx/       41개 (+ License-Kenney.txt)
    Resources/Particles/ 52개 (+ License-Kenney.txt)
    Scripts/UiKit/       UiKit.cs, UiDraw.cs, GameSettings.cs, SettingsPanel.cs, SettingsPanel.Credits.cs,
                         LoadingScreen.cs, GameSfx.cs, MissionUi.cs, TutorialHint.cs
    Scripts/UiKit/Editor/UiKitImport.cs
```

## 5. PC에서 붙이는 방법

1. `C:\Users\Admin\Extra-Booster`에서 툴킷 폴더만 가져옵니다(게임 워크트리의 커밋 안 된 작업은 건드리지 않음).
   ```
   git fetch origin claude/practical-planck-8ufpmj
   git checkout origin/claude/practical-planck-8ufpmj -- ui-toolkit
   ```
2. 미리 보기: `powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1 -WhatIf`
   예상 결과(처음 붙일 때): `복사 예정 : 132 개, 새것으로 바꿈: 0 개, 내용이 달라 건너뜀: 0 개`
   - **예전 툴킷을 이미 붙였다면** `-Update -WhatIf`로 바뀔 파일을 확인한 뒤 `-Update`로 실행합니다.
   - 바꾸기 전 파일은 게임 폴더의 `.uikit-backup\<시각>\`에 보관됩니다. 툴킷에 없는 파일은 건드리지 않습니다.
3. 실행: `powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1`
   (게임 폴더가 다른 곳이면 `-Game "경로\game"`)
4. Unity를 열어 콘솔 오류를 확인하고, 3절의 두 줄을 Game.cs에 넣습니다. 이어서 3-3절 표의 효과음 줄을 넣습니다.
5. 효과음을 들어 보고 어울리지 않는 것은 `UiKit.Sfx`의 이름을 바꿉니다.
6. 아이콘을 다시 만들 때:
   `"C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P ui-toolkit/blender/clay_icons.py -- game/Assets/Resources/Icons 256 set_gear`

## 6. 검증

| 항목 | 결과 | 근거 |
|---|---|---|
| 스크립트 9개 컴파일 | 확인(제한적) | `UnityEngine.Modules 2021.3.33` 참조 어셈블리로 `dotnet build` 오류 0·경고 0, 안드로이드 분기도 같음. `Handheld`는 참조 DLL에 없어 검사용 대역을 씀. **Unity 6000.7에서는 미확인** |
| 에디터 스크립트(UiKitImport) | 미확인 | UnityEditor 참조 DLL을 구하지 못해, 쓰는 API 모양만 흉내 낸 대역으로 문법만 확인 |
| 자원 이름 | 확인 | `UiKit.Sfx` 21개 이름, 코드가 부르는 아이콘·파티클·제목 그림이 모두 `Resources`에 있음 |
| 시작 화면·미션·상자 배치 | 확인(시안) | 같은 수치로 720×1280, 720×1600(노치 60) 시안. 회색 연기 구름 → 점토 구름, 상자 뚜껑, 보상 줄 간격을 고침. **실제 Unity 화면·움직임은 미확인** |
| 만든 사람들·안내 배치 | 확인(시안) | 720×1280·720×1080, 글자 크게에서 글이 버튼과 29px 떨어짐(처음엔 2px 겹쳐서 줄 간격을 줄임). **손가락 움직임은 미확인** |
| 바람 소리 | 미확인 | 코드로 만든 잡음이라 들어 보지 못함 |
| apply.ps1 -Update | 확인(제한적) | PowerShell 7.7.1: 예전 툴킷 + 사용자 수정이 있는 가짜 게임 폴더에서, 바뀐 3개만 백업 후 교체, 다시 실행 시 0개 |
| 설정 화면 배치 | 확인(시안) | 같은 수치로 그린 720×1280 시안과 720×1080 + 글자 크게 시안. 시안에서 찾은 `·` 빠짐, 100일 때 숫자 가림, 빈 공간을 고침. **실제 Unity 화면은 미확인** |
| 터치 입력(끌기·누르기) | 미확인 | OnGUI 마우스 이벤트로 구현. 실제 기기 확인 필요 |
| apply.ps1 | 확인(제한적) | PowerShell 7.7.1에서 빈 폴더에 132개 복사, 다시 실행해도 중복 없음. Windows PowerShell 5.1은 미확인 |
| 효과음 청취 | 미확인 | 소리를 들을 수 없음 |

## 7. 라이선스

- Kenney 효과음·파티클: CC0 1.0
- Jua, Black Han Sans: SIL Open Font License 1.1 (원문 `Resources/Fonts/OFL-*.txt`)
- 아이콘·시작 화면 그림·스크립트: 이 프로젝트에서 새로 만든 것
