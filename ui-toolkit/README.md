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

## 4. 폴더 구조

```
ui-toolkit/
  README.md                ← 이 문서
  apply.ps1                ← PC에서 한 번 실행하면 게임 Assets로 복사(덮어쓰기 없음)
  blender/clay_icons.py    ← 점토 아이콘 11종 렌더(Blender 5.3 / bpy 5.3.1)
  tools/settings_mockup.py ← 설정 화면 시안(코드와 같은 좌표·색·글꼴)
  preview/                 ← icons.png, fonts.png, settings_1280.png, settings_1080_bigtext.png
  game-overlay/Assets/     ← 게임의 Assets 폴더에 그대로 겹쳐 넣는 내용 (118개, 4.9MB)
    Resources/Icons/     check, m_far, m_roll, m_high, m_tap, m_perfect, chest, set_gear, set_music, set_sound, set_vibrate
    Resources/Fonts/     Jua-Regular.ttf, BlackHanSans-Regular.ttf (+ OFL)
    Resources/Sfx/       41개 (+ License-Kenney.txt)
    Resources/Particles/ 52개 (+ License-Kenney.txt)
    Scripts/UiKit/       UiKit.cs, GameSettings.cs, SettingsPanel.cs
```

## 5. PC에서 붙이는 방법

1. `C:\Users\Admin\Extra-Booster`에서 툴킷 폴더만 가져옵니다(게임 워크트리의 커밋 안 된 작업은 건드리지 않음).
   ```
   git fetch origin claude/practical-planck-8ufpmj
   git checkout origin/claude/practical-planck-8ufpmj -- ui-toolkit
   ```
2. 미리 보기: `powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1 -WhatIf`
   예상 결과: `복사 예정 : 118 개, 이미 있어 건너뜀: 0 개`
3. 실행: `powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1`
   (게임 폴더가 다른 곳이면 `-Game "경로\game"`)
4. Unity를 열어 콘솔 오류를 확인하고, 3절의 세 줄을 Game.cs에 넣습니다.
5. 효과음을 들어 보고 어울리지 않는 것은 `UiKit.Sfx`의 이름을 바꿉니다.
6. 아이콘을 다시 만들 때:
   `"C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P ui-toolkit/blender/clay_icons.py -- game/Assets/Resources/Icons 256 set_gear`

## 6. 검증

| 항목 | 결과 | 근거 |
|---|---|---|
| 스크립트 3개 컴파일 | 확인(제한적) | `UnityEngine.Modules 2021.3.33` 참조 어셈블리로 `dotnet build` 오류 0, 안드로이드 분기 오류 0. **Unity 6000.7에서는 미확인** |
| 효과음 연결 | 확인 | `UiKit.Sfx`의 14개 이름이 모두 `Resources/Sfx`에 있음 |
| 설정 화면 배치 | 확인(시안) | 같은 수치로 그린 720×1280 시안과 720×1080 + 글자 크게 시안. 시안에서 찾은 `·` 빠짐, 100일 때 숫자 가림, 빈 공간을 고침. **실제 Unity 화면은 미확인** |
| 터치 입력(끌기·누르기) | 미확인 | OnGUI 마우스 이벤트로 구현. 실제 기기 확인 필요 |
| apply.ps1 | 확인(제한적) | PowerShell 7.7.1에서 118개 복사, 다시 실행해도 중복 없음. Windows PowerShell 5.1은 미확인 |
| 효과음 청취 | 미확인 | 소리를 들을 수 없음 |

## 7. 라이선스

- Kenney 효과음·파티클: CC0 1.0
- Jua, Black Han Sans: SIL Open Font License 1.1 (원문 `Resources/Fonts/OFL-*.txt`)
- 아이콘·스크립트: 이 프로젝트에서 새로 만든 것
