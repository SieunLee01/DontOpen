# 열지 마! (Do Not Open)

한국 민속 괴담을 카툰 호러 스타일로 풀어낸 탑뷰 로그라이크 슈터 프로토타입입니다.
주인공은 금은보화를 노리고 귀신 들린 흉가에 숨어든 도적. 전우치처럼 부적으로 방마다 귀신을 물리치고,
항아리를 깨서 엽전을 털고, 도깨비 대장을 쓰러뜨린 뒤 보물을 챙겨 저승 문으로 빠져나가세요.

## 실행
- Unity **6000.6.3f1** (URP 2D)
- `Assets/Scenes/Game.unity` 를 열고 Play

## 조작
| 입력 | 키보드 | 게임패드 |
|---|---|---|
| 이동 | WASD | 왼쪽 스틱 |
| 부적 던지기 | 방향키 | 오른쪽 스틱 |
| 일시정지 | ESC | Start |
| 재시작 | R | Select |
| 아이템 획득·구매 | ENTER / SPACE | A |

### 테스트용 디버그 키
에디터 Play / Development Build 에서만 작동하며 정식 빌드에는 포함되지 않습니다 (`DebugCheats.cs`).

| 키 | 기능 |
|---|---|
| F1 | 도움말 표시/숨기기 |
| F2 | 무적 켜기/끄기 |
| F3 | 체력 가득 회복 |
| F4 | 현재 방의 적 모두 처치 |
| F5 / F6 | 신당 / 보스방으로 순간이동 |
| F7 | 엽전 +50냥 |
| F8 | 게임 속도 1배 ↔ 2배 |
| F9 | 다음 스테이지로 |
| 1~9 | 아이템 바로 획득 (Items.cs 순서) |

## 특징
- **3개 스테이지** – 사랑채 → 안채 → 사당. 저승 문을 지나면 다음 스테이지로 (아이템·엽전·체력 유지). 뒤로 갈수록 방이 많아지고 귀신이 많고 단단해지며, 도깨비 대장도 탄막이 늘어남 (`Stages.cs` 에서 숫자 조절)
- **절차적 던전 생성** – 스테이지마다 방 7~9 / 9~11 / 11~13개, 가장 먼 막다른 방에 보스, 다른 막다른 방에 신당(아이템방)
- **귀신 6종 + 보스** – 도깨비불(추적), 물귀신(돌진), 처녀귀신(순간이동·탄막), 달걀귀신(반사 이동), 도깨비 대장(패턴형 보스, 2페이즈)
  - 2막부터: **야광귀**(닿으면 엽전 30%를 훔쳐 도망, 머리 위 8초 타이머 안에 잡으면 되찾고 +2냥), **어둑시니**(맞지 않으면 점점 커지고 빨라짐, 맞을 때마다 줄어듦)
- **항아리와 엽전** – 방의 귀신을 모두 물리치면 항아리가 반짝이며 깰 수 있게 되고, 깨면 엽전 1~5냥이 나옴
- **보스 보상** – 보물 1~2개. 2개면 하나만 선택, 1개면 떠돌이 상인(보따리)과 둘 중 하나 선택 → 상인은 물건 3개를 15냥씩 판매 (여러 개 구매 가능)
- **확인 후 획득** – 아이템·상점 물건·상인 보따리에 닿으면 화면 아래에 이름·설명·가격 안내 창이 뜨고, ENTER / SPACE (패드 A) 를 눌러야 획득·구매
- **민속 아이템 9종** – 팥 주머니, 엽전, 복숭아 나뭇가지, 짚신, 무당 방울, 굵은 소금, 청동 거울, 삼신 실타래, 호랑이 발톱
- **분위기 연출** – 2D 라이트(달빛 + 등불), 비네트·필름 그레인·블룸 후처리, 화면 흔들림, 피격 플래시
- **프리팹 기반 구조** – 플레이어·귀신·탄환·아이템·장애물이 모두 프리팹. 코드는 `GameAssets` 에 연결된 프리팹을 배치만 하므로 그림·크기·충돌·조명을 에디터에서 직접 수정

## 프로젝트 구성
| 위치 | 내용 |
|---|---|
| `Assets/Prefabs/` | 프리팹 (Player, Talisman, EnemyBullet, Jar, ItemPickup, HealPickup, ExitPortal, CoinPickup, ShopSign, `Ghosts/` 귀신 5종, `UI/TitleScreen`) |
| `Assets/Prefabs/GameAssets` | 게임이 쓰는 프리팹·바닥·UI·아이템 아이콘 목록 (GameManager 에 연결) |
| `Assets/Art/Sprites/` | 모든 그림 PNG (`Player`, `Ghosts`, `Room`, `UI`, `Items`) |
| `Assets/Scenes/Game.unity` | 게임 씬 (Main Camera + GameManager) |

## 그림 교체하기
가장 쉬운 방법은 **같은 이름의 PNG 를 덮어쓰기** 입니다.
1. `Assets/Art/Sprites/` 의 PNG(예: `Ghosts/wisp.png`)를 그림 프로그램으로 열어 덧그리거나 새로 그립니다.
2. **같은 크기·같은 이름**으로 저장하면 Unity 가 자동으로 다시 불러옵니다.

새 파일로 바꾸고 싶다면:
1. PNG(배경 투명)를 `Assets/Art/Sprites/` 아래에 넣습니다 — **256px = 게임 속 1칸** 으로 자동 설정됩니다.
2. `Assets/Prefabs/` 에서 프리팹을 더블클릭해 엽니다.
3. Sprite Renderer 의 **Sprite** 칸에 새 PNG 를 끌어다 놓고, 크기·충돌 범위(Circle Collider 2D 초록 원)를 눈으로 맞춘 뒤 저장합니다.

| 그림 | 파일 | 기준 크기 |
|---|---|---|
| 플레이어·일반 귀신 | `Player/player`, `Ghosts/*` | 256×256 |
| 보스 | `Ghosts/dokkaebi_boss` | 512×512 |
| 부적 | `Player/talisman` | 128×128, 위쪽을 향하게 (날아가는 방향으로 자동 회전) |
| 바닥 | `Room/floor` | 가로:세로 15:9 (예 1500×900) — 어떤 크기든 방에 꽉 차게 늘어남. 스테이지마다 색이 입혀짐 |
| 스테이지별 바닥 (선택) | 새 PNG | 15:9. GameAssets 의 **Stage Floors** 칸(0 사랑채, 1 안채, 2 사당)에 넣으면 그 스테이지는 그 그림을 색 없이 그대로 사용 |
| 아이템 아이콘 | `Items/item_0~8` | 192×192, 순서 = 팥 주머니, 엽전, 복숭아 나뭇가지, 짚신, 무당 방울, 굵은 소금, 청동 거울, 삼신 실타래, 호랑이 발톱 |
| 체력 | `UI/soul`, `UI/soul_empty` | 128×128 |
| 엽전 | `UI/coin` | 128×128 (바닥의 엽전과 화면 왼쪽 위 아이콘에 함께 쓰임) |
| 상인 보따리 | `Room/shop_bundle` | 256×256 |
| 타이틀 배경 | `UI/title_background` | 1920×1080 (16:9). 화면 비율이 달라도 꽉 차게 맞춰짐 |
| 타이틀 로고 | 새 PNG (배경 투명) | 자유 (예 1600×700). `TitleScreen` 프리팹의 **Logo** 에 넣으면 글자 제목 대신 표시 |

### 타이틀 화면 꾸미기
`Assets/Prefabs/UI/TitleScreen` 프리팹을 더블클릭해 열면 화면 구성을 눈으로 보며 바꿀 수 있습니다.
- **Background** 의 Image → Source Image 에 배경 일러스트
- **Logo** 의 Image → Source Image 에 로고 PNG (Preserve Aspect 켜짐). 비워 두면 게임에서는 숨겨지고 **LogoText** 글자가 보입니다
- 위치·크기는 Rect Tool(단축키 T)로 끌어서 조절, 글자 내용·색·크기는 각 Text 컴포넌트에서 수정

> 게임은 어두운 조명 아래서 보이므로 그림은 약간 밝고 채도 높게 그리는 편이 좋습니다.
> 빠진 프리팹·그림은 메뉴 **Do Not Open → Create Missing Prefabs & Art** 로 다시 만들 수 있습니다 (기존 파일은 덮어쓰지 않음).

## 코드 구조 (`Assets/Scripts/Runtime`)
| 파일 | 역할 |
|---|---|
| `GameManager.cs` | 게임 상태(타이틀/플레이/일시정지/사망/클리어), 카메라·조명·후처리 구성 |
| `GameAssets.cs` | 프리팹·그림 목록 (ScriptableObject) |
| `Stages.cs` | 스테이지 3개의 이름·방 수·난이도·바닥 색 |
| `Dungeon.cs` | 그리드 기반 던전 생성, BFS 거리로 특수방 배치 |
| `Room.cs` | 벽·문 생성, 장애물·적 배치, 전투 시작/종료, 보상 |
| `Player.cs` | 이동·사격·스탯·피격 |
| `Enemy.cs` | 귀신 공통 (체력, 등장 연출, 피격, 접촉 피해) |
| `Wisp` · `Mulgwisin` · `Cheonyeo` · `Dalgyal` · `Yagwanggwi` · `Eodukssini` · `DokkaebiBoss` | 귀신별 AI (상태 머신), 보스 패턴 |
| `Projectile.cs` | 부적·적 탄 |
| `Items.cs` · `ItemPickup.cs` · `HealPickup.cs` · `ExitPortal.cs` | 아이템 정의와 획득(상점 가격 포함), 회복, 출구 |
| `Jar.cs` · `CoinPickup.cs` · `ShopSign.cs` | 깨지는 항아리, 엽전, 떠돌이 상인 |
| `Interactable.cs` | 닿으면 안내 창이 뜨고 ENTER / SPACE 로 사용하는 물건의 공통 기반 |
| `Hud.cs` | 코드로 구성한 uGUI HUD, 미니맵, 보스 체력바 |
| `TitleScreen.cs` · `UIFont.cs` | 타이틀 화면 프리팹 제어, 한글 UI 글꼴 |
| `DebugCheats.cs` | 테스트용 치트 키 (에디터 전용) |
| `Art.cs` | 임시 그림 생성기 (PNG 로 저장하는 데 사용, 이펙트 조각) |