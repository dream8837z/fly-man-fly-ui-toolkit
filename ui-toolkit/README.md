# 게임 UI 툴킷 — "Fly, Man, Fly"용 무료 자료 조사와 연결 준비

조사일 2026-12-13. 이 폴더의 파일은 모두 무료이고 상업적으로 써도 됩니다(라이선스는 맨 아래).

## 1. 결론

지금 게임 화면은 **OnGUI**로 그립니다. 그래서 에셋 스토어 UI 키트의 프리팹(UGUI)은 바로 붙지 않습니다.
바로 쓸 수 있는 것은 **텍스처·폰트·효과음·아이콘처럼 "재료"인 것**뿐이라, 그런 재료를 골라 미리 넣어 두었습니다.

| 우선순위 | 무엇 | 이 폴더에 | 효과 |
|---|---|---|---|
| 1 | **점토 미션 아이콘 7종**(Blender 스크립트로 직접 렌더) | ✅ `Resources/Icons` | 위원회 UI/UX 사양의 m_far·m_roll·m_high·m_tap·체크 + 초록 당기기·상자 |
| 2 | **한글 게임 폰트** Jua(본문)·Black Han Sans(큰 숫자) | ✅ `Resources/Fonts` | 기본 글꼴보다 캐주얼 게임다운 인상 |
| 3 | **효과음** Kenney Interface·Impact·Pizzicato 징글 | ✅ `Resources/Sfx` (133개, 1.5MB) | 미션 완료·상자·착지·구르기 소리 |
| 4 | **파티클 텍스처** Kenney Particle Pack | ✅ `Resources/Particles` (52개, 128px) | 별·불꽃·흙먼지 터짐 |
| 5 | **UiKit.cs**: 폰트·아이콘·효과음·진동·팝·숫자 굴리기 | ✅ `Scripts/UiKit` | OnGUI에 바로 쓰는 도구 |
| 6 | **PrimeTween 1.5.3**(무료 트윈) | ⚙️ `apply.ps1 -WithPrimeTween` | 선택. 지금 OnGUI 구조에서는 UiKit의 함수로도 충분 |

## 2. 조사한 툴셋 (방치형·아케이드·하이퍼캐주얼)

| 이름 | 종류 | 가격·라이선스(확인한 값) | 이 게임에 맞나 | 링크 |
|---|---|---|---|---|
| Kenney UI Pack / UI Pack – Adventure | 2D UI 스프라이트 | 무료, CC0 | 나무·갈색 패널이 원시 시대 테마와 어울림. 평면 그림이라 점토 아이콘과 섞을 땐 톤 확인 필요 | kenney.nl/assets/ui-pack |
| Kenney Interface / Impact Sounds, Music Jingles | 효과음 | 무료, CC0 | ✅ 포함 | kenney.nl |
| Kenney Particle Pack | 파티클 텍스처 | 무료, CC0 | ✅ 포함 | kenney.nl |
| Google Fonts Jua, Black Han Sans | 한글 폰트 | 무료, SIL OFL 1.1 | ✅ 포함 | github.com/google/fonts |
| **PrimeTween** 1.5.3 (2026-11-17) | 트윈·애니메이션 | 무료. npm(UPM)으로 설치할 때 파생 프로젝트에 쓸 수 있고, 소스 재배포는 금지 | DOTween보다 할당이 없고 빠름(제작자 벤치마크). UGUI로 옮길 때 특히 유용 | github.com/KyryloKuzyk/PrimeTween |
| Nice Vibrations (Lofelt → Meta) | 모바일 진동 | 무료, MIT | iOS 진동까지 필요할 때. 지금은 UiKit의 안드로이드 진동으로 대신함 | github.com/Lofelt/NiceVibrations |
| Cartoon FX Remaster **Free** | 파티클 프리팹 | 무료(Asset Store). Built-in·URP·HDRP 지원 | 착지·코인·폭발 연출에 좋음. Unity 계정으로 직접 받아야 함 | assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565 |
| Free Casual Buttons Pack (traint) | 버튼 스프라이트 216개 | 무료(Asset Store). Built-in 지원 | 버튼 모양만 필요할 때 | assetstore.unity.com/packages/2d/gui/free-casual-buttons-pack-307406 |
| UI Toolkit 샘플 "Dragon Crashers" | 예제 프로젝트 | 무료(Unity 공식) | 참고용. 화면 구조를 UI Toolkit으로 바꿀 때만 | unity.com 블로그 |
| Casual, Hypercasual, Idle Game UI Kit (Moralabs) | UI 키트 | **$29.99**, 2019년 | 오래됨 | 에셋 스토어 152814 |
| Idle Game Vertical UI Kit (KUMAPET) | 방치형 세로 UI | **$39.99** | 방치형 화면 구성 참고 | 에셋 스토어 315169 |
| GUI Pro – Casual Game (LayerLab) | UI 키트 | 유료(가격 미확인), 2026-10-14 갱신 | 업계에서 많이 쓰는 스타일 | 에셋 스토어 176695 |
| Hyper Casual UI Pack (Smashy Tech), Casual Game UI Kit – Mobile (MagicJC) | UI 키트 | 가격 미확인 | 후자는 Built-in만 지원 | 에셋 스토어 375832 / 385944 |

유료 키트는 OnGUI 구조와 맞지 않고 비용이 들어 넣지 않았습니다.

## 3. 폴더 구조

```
ui-toolkit/
  apply.ps1                  ← PC에서 한 번 실행하면 게임에 복사(덮어쓰기 없음)
  blender/clay_icons.py      ← 점토 아이콘 렌더 스크립트(Blender 5.3 / bpy 5.3.1)
  preview/icons.png          ← 아이콘 256px + 34px(실제 크기) 미리보기
  preview/fonts.png          ← 폰트 미리보기(빠진 기호 확인용)
  game-overlay/Assets/       ← 게임의 Assets 폴더에 그대로 겹쳐 넣는 내용
    Resources/Icons/   check, m_far, m_roll, m_high, m_tap, m_perfect, chest (.png)
    Resources/Fonts/   Jua-Regular.ttf, BlackHanSans-Regular.ttf (+ OFL)
    Resources/Sfx/     *.ogg (+ License-Kenney.txt)
    Resources/Particles/ *.png (+ License-Kenney.txt)
    Scripts/UiKit/UiKit.cs
```

## 4. PC에서 붙이는 방법

1. 이 브랜치를 PC 저장소로 가져옵니다(게임 워크트리 말고 `C:\Users\Admin\Extra-Booster`에서).
   ```
   cd C:\Users\Admin\Extra-Booster
   git fetch origin claude/practical-planck-8ufpmj
   git checkout origin/claude/practical-planck-8ufpmj -- ui-toolkit
   ```
   예상 결과: `ui-toolkit` 폴더만 생깁니다. 게임 워크트리의 커밋 안 된 작업은 건드리지 않습니다.
2. 무엇이 복사될지 먼저 봅니다.
   ```
   powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1 -WhatIf
   ```
   예상 결과: `복사 예정 : 198 개, 이미 있어 건너뜀: 0 개`(같은 이름이 이미 있으면 그만큼 건너뜀으로 나옵니다).
3. 실제로 복사합니다. PrimeTween까지 넣으려면 `-WithPrimeTween`을 붙입니다.
   ```
   powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1
   ```
   예상 결과: `복사함 : 198 개`. 게임 폴더가 다른 곳이면 `-Game "경로\game"`을 붙입니다.
4. Unity를 열면 새 파일을 가져옵니다. 컴파일 오류가 없는지 콘솔에서 확인합니다.
5. 아이콘을 다시 만들거나 고칠 때:
   ```
   "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P ui-toolkit/blender/clay_icons.py -- game/Assets/Resources/Icons 256
   ```
   특정 아이콘만 만들려면 맨 뒤에 `m_roll chest`처럼 이름을 붙입니다.

## 5. Game.cs에서 쓰는 예 (지금 코드는 건드리지 않음)

```csharp
// 글꼴: 스타일을 만드는 곳에서 한 줄
UiKit.ApplyFont(textStyle);            // 본문 Jua
UiKit.ApplyFont(bigStyle, isTitle: true); // 큰 숫자 Black Han Sans

// 미션 행 아이콘: 새 아이콘이 있으면 쓰고, 없으면 기존 DrawIcon
if (!UiKit.DrawIcon(new Rect(36, ry + 3, 44, 44), "m_roll")) DrawIcon(new Rect(36, ry + 3, 44, 44), "bounce");

// "상자까지 ●●○" — 글꼴에 ● ○ 이 없으므로 점으로 그린다
UiKit.DrawIcon(new Rect(150, y + 8, 30, 30), "chest");
UiKit.DotProgress(new Rect(186, y + 14, 70, 18), stars % 3, 3, new Color(0.36f, 0.78f, 0.25f), new Color(0, 0, 0, 0.18f), chestPopTime);

// 미션 완료 순간
UiKit.Play(UiKit.Sfx.MissionDone); UiKit.HapticMedium();
// 상자 열림
UiKit.Play(UiKit.Sfx.Chest); UiKit.HapticHeavy();

// 완료 알림 카드 팝(0.25초) / 레벨 배지 펀치(1→1.2→1, 0.3초)
UiKit.Scaled(cardRect, UiKit.PopIn(noticeStart), () => DrawNotice(cardRect));
UiKit.Scaled(badgeRect, UiKit.Punch(levelUpTime), () => DrawLevelBadge(badgeRect));

// 결과 화면 코인 숫자 굴리기
static readonly UiKit.Counter coinCounter = new UiKit.Counter();
Text(rect, "+" + Balance.Num((long)coinCounter.Step(lastCoins, 0.12f, UiKit.Sfx.Tick)), 34, TextAnchor.MiddleCenter, Color.white);
```

## 6. 검증 결과

| 항목 | 결과 | 근거 |
|---|---|---|
| 아이콘 7종 렌더 | 확인 | bpy 5.3.1로 렌더. 256px·34px 미리보기 `preview/icons.png`. 체크 표시 방향, 구르기 얼굴, 탭 고리를 한 번씩 고침 |
| UiKit.cs 컴파일 | 확인(제한적) | `UnityEngine.Modules 2021.3.33` 참조 어셈블리로 `dotnet build` 오류 0·경고 0, `UNITY_ANDROID` 분기도 오류 0. **Unity 6000.7 에디터에서는 미확인** |
| apply.ps1 | 확인(제한적) | PowerShell 7.7.1에서 가짜 게임 폴더로 시험: 미리보기, 198개 복사, 기존 파일 건너뜀, 다시 실행해도 중복 없음, manifest.json 유효 JSON, 잘못된 경로면 종료 코드 1. **Windows PowerShell 5.1에서는 미확인**(한글 깨짐을 막으려고 BOM을 붙여 저장함) |
| 폰트 글자 | 확인 | 게임 문구 7줄을 렌더(`preview/fonts.png`). 한글·숫자·`+ / ! K km` 정상. **`·` `●` `○` 는 두 폰트 모두 없음** → `DotProgress`로 대신 그림 |
| 효과음 매핑 | 미확인 | 소리를 들을 수 없어 파일 이름으로 골랐습니다. `UiKit.Sfx`의 이름만 바꾸면 됩니다 |
| 기존 아이콘과 톤 | 미확인 | 기존 booster·coin 등은 PC에만 있어 비교하지 못했습니다. 색·조명이 다르면 `clay_icons.py`의 `setup_scene()`의 조명 세기와 색 상수를 맞춥니다 |

## 7. 주의

- 용량: 폰트 3MB(Jua 2.1MB), 전체 약 5.3MB. 안드로이드 빌드 크기가 그만큼 늘어납니다. 필요 없으면 `Resources/Sfx`에서 안 쓰는 소리를 지우세요.
- Resources 폴더 안의 파일은 쓰지 않아도 빌드에 모두 들어갑니다.
- PrimeTween은 npm 레지스트리에서 받습니다. 저장소에 소스를 넣어 배포하는 것은 라이선스상 금지입니다.

## 8. 라이선스

- Kenney 효과음·파티클: CC0 1.0 (출처 표기 의무 없음, 권장: "Kenney.nl")
- Jua, Black Han Sans: SIL Open Font License 1.1 (폰트 파일 단독 판매 금지, 게임에 넣는 것은 허용). 원문은 `Resources/Fonts/OFL-*.txt`
- 점토 아이콘·clay_icons.py·UiKit.cs·apply.ps1: 이 프로젝트에서 새로 만든 것
