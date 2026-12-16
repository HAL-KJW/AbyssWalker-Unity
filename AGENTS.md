# AbyssWalker — 작업 인수인계 (AGENTS.md)

Claude와 Codex가 번갈아 작업한다(동시 작업 없음). 이 파일을 먼저 읽고 필요한 문서만 확인한다.

## 프로젝트
- 3D 쿼터뷰(45도) 로그라이트 슈터. 방 단위 던전(하데스식).
- Unity 6000.7.0f1(6.7), URP 17.7, New Input System, AI Navigation(NavMesh), C#.
- 씬: `Assets/Scenes/SampleScene.unity` 하나. 사용자 IDE: Visual Studio 2022.
- 에디터 조작은 Unity MCP(`com.coplaydev.unity-mcp`) 패키지로 가능.
- [게임 기획서](Docs/GAME_DESIGN.md) · [개발 로드맵](Docs/ROADMAP.md) (프로토타입 → 알파 → 베타).

## 폴더 구조
- `Docs/Models/Enemies/캐릭터명/` 적 모델 원본 보관. 컨셉아트는 `Docs/ConceptArt/캐릭터명/`, Unity 적용본은 `Assets/Art/Models/Enemies/캐릭터명/`(FBX·텍스처·재질·Animator)에 둔다.
- `Assets/Scripts/` 기능별 폴더
  - `Player/` 이동·회전·체력·스태미나·달리기, `Dodge/` 대시/구르기(DodgeData SO)
  - `Input/` InputReader + `PlayerInputActions.cs`(자동생성. 액션 추가 시 이 파일도 같이 갱신)
  - `Weapon/` Weapon → RangedWeapon / MeleeWeapon, `*Data`(SO) + `*RuntimeData`(런타임 스탯), WeaponSystem(2슬롯·교체 쿨타임), BulletPool, `SwapSkills/`(SwapSkill SO: BackstepShot, ShadowStab)
  - `Enemy/` EnemyController(NavMesh+상태머신, 사망 시 판정·방 진행 즉시, 풀 반환은 사망 모션 뒤), EnemyAnimator(AI 상태→Animator, 공격 속도를 예고·회복 시간에 맞춤), EnemyData SO, EnemyPool, EnemyTelegraph(바닥 예고), `Attacks/`(근접·사수·돌격, EnemyAttackBase 상속)
  - `Room/` RoomController(입장→문 잠금→웨이브→클리어→보상→출구), RoomData SO(웨이브·소환예고), RoomExit/RoomDoor, SpawnMarker, DestructibleObstacle
  - `Dungeon/` DungeonManager(방 생성·출구 선택·NavMesh 재굽기·페이드), DungeonData SO
  - `Reward/` RewardData SO(UpgradeReward·HealReward), RewardPickup(E키)
  - `Upgrade/` UpgradeData SO(슬롯·희귀도), StatUpgrade/PiercingUpgrade, UpgradePool, PlayerUpgrades
  - `UI/` HUD, 무기 HUD, 교체 쿨타임, 데미지 숫자, 보상 3택(RewardSelectionUI), 결과 화면
  - `GameManager/` 게임 상태·일시정지, `Camera/`, `Effects/`(피격 플래시·근접 스윙)
- `Assets/Data/` 모든 수치 SO: Weapons, SwapSkills, Dodge, Enemies, Rooms, Dungeons(Dungeon_Tutorial), Rewards, Upgrades(UpgradePool_Tutorial)
- `Assets/Preferbs/`(오타 폴더명 그대로 사용) 총알, Enemies, Rooms(Room_A/B/C/Final), UI
- 레이어: Bullet, EnemyBullet

## 조작
WASD 이동, 마우스 조준/공격, Q 무기 교체, R 장전, Shift 달리기, Space 회피, E 상호작용
- 테스트 전용 F8: 에디터·개발 빌드에서 현재 체력과 강화를 유지해 보스전으로 바로 이동. DungeonManager의 Boss Test Key에서 변경 가능.

## 현재 기획 (요약)
- 슬롯: 총 1 + 근접 1, 둘 다 주무기. 시작 권총+단검 → 허브에서 런마다 계열 선택(총: 샷건/라이플/스나이퍼, 근접: 카타나/둔기/너클) → 그 계열 전용 강화 획득.
- 계열 성격: 라이플 저뎀·대탄창·빠른장전 / 샷건 확산·근거리·느린장전 / 스나이퍼 고뎀·소탄창·관통 / 카타나 중~빠른 공속 / 둔기 느림·고뎀·넉백·범위 / 너클 빠름·기동성. 탄약 무한, 장전만.
- 회피: 손에 든 무기 기준. 대시=단검·라이플·카타나·너클, 구르기=권총·샷건·스나이퍼·둔기. 회피 중 교체 불가.
- 교체: 바꿔 든 무기의 교체 스킬 발동(근접=파고들기, 총=빠지기/견제+탄창 즉시 충전), 스태미나 소모 없음, 교체 쿨타임(약 5초).
- 스태미나: 달리기·회피·근접 공격에 소모, 총은 소모 없음.
- 밸런스 방향: 근접은 위험한 대신 딜 높게. 치명타는 모든 무기 공용 필드.
- 던전: 방이 일렬로 이어짐. 클리어 → 보상 → 출구 문 1~3개(문 위에 다음 방 보상 아이콘) 선택. 마지막에 보스.
- 파괴 가능한 상자는 기본 체력 1. 플레이어·일반 적·보스 공격에 부서지며 벽과 기둥은 유지.
- 강화: 하데스 축복식 슬롯(총 공격/근접 공격/회피/교체 스킬/패시브), 행동 슬롯은 1개씩. 공통 강화와 계열 강화를 섞어서 등장. 튜토리얼 구간은 공통 강화만.
- 진행: 튜토리얼 맵(튜토리얼 보스) → 허브 휴식처 → 포탈 던전 순차 해금(던전마다 컨셉·보스).
- 사망: 허브 귀환, 런 강화 초기화, 해금·영구 재화 유지. 영구 성장은 허브 강화가 1차, 무기 숙련도 2차.
- 스토리 핵심(스포일러): 아버지는 현실에서 이미 복수를 끝냈다. 기억 없이 이면세계에서 깨어나 포탈을 깰 때마다 과거를 떠올린다. 딸의 사건과 복수 동기, 얼굴을 가린 로브 차림의 허브 NPC가 딸이라는 사실은 후반에 공개한다.
- 포탈 디자인: 범인의 생전 삶으로 공간을 정하고 아버지의 복수 방식으로 환경을 뒤튼다. 일반 적과 보스에는 범인의 내면을 담는다. 배경은 기억 회복 후 의미가 달라지는 복선으로 쓴다.
- 분위기: 지역마다 다른 불안과 공포를 살리고 바디 호러는 선택적으로 쓴다. 호쾌한 전투에서는 냉정한 광기 → 잠재된 광기 → 폭발적인 광기, 고요한 허브에서는 아버지의 다정함이 드러난다.

## 코딩 규칙
- 주석은 한국어로 짧고 쉽게.
- 수치·설정 하드코딩 금지: `[SerializeField]`, ScriptableObject(`Assets/Data/`), 씬 오브젝트로 노출해 사용자가 Inspector에서 바꿀 수 있게. UI도 씬 오브젝트로.
- 확장성 우선: 새 무기/적/강화/보상은 기존 추상 클래스(Weapon, SwapSkill, EnemyAttackBase, UpgradeData, RewardData) 상속 + SO 추가로 끝나게.
- 게임 업계식 구조(데이터/런타임 분리, 이벤트, 풀링). 스파게티·정크 코드 금지, Update 내 할당·Find 금지 등 최적화 고려.

## 토큰 절약
- 단순 작업은 바로 처리한다. 프로젝트 전체 탐색과 변경 없는 파일의 반복 조회를 피하고 필요한 구간만 읽는다.
- 로그는 오류와 핵심 결과부터 확인한다. 이미지는 작은 미리보기로 확인하고 필요한 부분만 확대한다.
- 진행 보고는 주요 변경과 문제 위주로 짧게 한다. 완료 보고에는 결과와 남은 문제만 간단히 적는다.
- 인수인계는 기존 항목을 갱신한다. 지난 기록은 [작업 이력](Docs/WORK_HISTORY.md)에 옮기고 관련 항목만 필요할 때 읽는다.
- 모델 작업(Blender)과 Unity 적용처럼 큰 단계는 스레드를 나눠 대화가 길어지지 않게 한다.
- 플레이 테스트 전에 일시정지·게임오버·백그라운드 정지를 먼저 해제하고, 기존 적·방 진행처럼 검증을 방해하는 요소를 정리한다.
- 확인용 스크린샷은 꼭 필요한 한두 장만 찍는다.
- 토큰 절약을 위해 작업 품질을 낮추거나 필수 검증을 생략하지 않는다.

## 리깅·애니메이션 규칙
Claude와 Codex는 모든 캐릭터의 리깅과 모든 애니메이션 제작에 아래 절차를 적용한다. 토큰 절약을 이유로 조사·분석·검증·개선을 생략하지 않는다.

### 1. 캐릭터 분석
- 리깅 전에 캐릭터의 설정·외형·성격·감정·신체 구조·재질·전투 방식을 분석한다. 대기 중에도 드러나는 고유한 습관을 정하고, 공격 준비·발동·회복·피격·사망에서 그 습관과 자세가 어떻게 달라질지 설계한다.

### 2. 참고 영상 조사
- 사용자가 제공한 영상이 있으면 먼저 분석한다. 제공 여부와 관계없이 제작 전에 캐릭터의 체형과 전투 방식에 어울리는 기존 게임의 애니메이션과 실제 사람·동물 등 생물의 움직임을 인터넷에서 직접 조사한다.
- 검색 결과나 글만으로 분석을 대신하지 않는다. 실제 영상을 직접 재생해 확인한다. 접근할 수 없는 영상이나 구간은 그 한계를 명확히 알리고, 직접 확인한 내용만 분석 결과로 보고한다.

### 3. 프레임 분석과 동작 설계
- 참고 영상을 프레임 단위로 살펴 선행 동작부터 접촉·반동·후속 동작과 회복까지 걸리는 시간을 잰다. 무게중심 이동, 관절이 움직이는 순서, 접지, 가속·감속과 관성이 타격감에 어떤 영향을 주는지 분석한다.
- 실제 공격 코드와 프리팹에서 예고·판정·회복 시간과 이동 주체를 확인한다. 분석한 동작을 캐릭터의 신체 구조와 개성에 맞게 재해석하고, 타격 자세와 실제 판정 시점을 맞춘다.
- 발이나 손으로 몸을 지탱하는 지점을 정하고 무게중심을 옮긴다. 힘을 모으는 선행 동작, 타격 직전의 가속, 충격 직후의 반동과 감속을 구분한다. 골반·몸통·팔다리가 힘을 전달하는 순서에 맞춰 움직이고 멈추는 시점을 다르게 한다.
- 45도 쿼터뷰에서 실루엣만으로 공격 종류와 방향이 읽히도록 하고, 연타·페이즈 변화는 같은 동작에서도 자세와 리듬으로 구분한다.

### 4. 재질과 신체 구조에 맞춘 리깅
- 몸과 따로 움직일 수 있는 부품은 연출에 필요하면 분리하고 전용 뼈로 제어한다. 예를 들어 사수형은 공격 준비 중 후광이 회전하고 사망 시 몸과 따로 떨어진다.
- 모든 모델은 리깅 전에 부위별 재질과 움직임을 살펴 뼈 배치와 가중치를 정한다.
- 가면·갑옷판·금속 장식처럼 단단한 부품은 조각별로 기준 뼈에 고정해 크기와 형태를 유지한다. 관절과 근육은 굽힐 때 부피가 자연스럽게 유지되도록 가중치를 나눈다.
- 천·머리카락은 고정되는 부분과 늘어지는 부분을 구분한다. 끝부분은 몸의 움직임에 조금 늦게 따라오고 멈춘 뒤 자연스럽게 가라앉도록 한다.
- 리깅 후 큰 동작과 모션 전환에서 단단한 부품의 울렁임, 관절 눌림, 천의 늘어짐과 관통을 확인하고 보정한다.

### 5. 영상 검증과 개선
- 제작한 동작과 전환을 실제 게임과 같은 45도 쿼터뷰 영상으로 렌더링하고 직접 재생해 확인한다.
- 참고 영상과 주요 자세·타이밍을 비교한다. 정상 속도에서 자연스러움·무게감·타격감·생동감·감정 표현을 평가하고, 어색한 구간은 느리게 재생해 접지·관통·판정 시점·전환을 점검한다.
- 부족한 부분은 스스로 수정하고 같은 구간을 다시 렌더링해 개선 여부를 직접 확인한다. 코드 실행이나 애니메이션 생성 성공만으로 완료 처리하지 않는다.

## 인수인계 규칙
- Claude와 Codex는 기획 관련 작업 전에 `Docs/GAME_DESIGN.md`의 해당 부분을 읽는다. 기획이 바뀌면 기획서와 이 요약을 함께 갱신한다. 아이디어와 미정 사항은 확정 전에 사용자에게 묻는다.
- git: 작업 브랜치 `Roguelite_Proto`, main에 머지. 커밋 작성자 `HAL_KJW`. 커밋 메시지는 짧은 한국어(예: "달리기, 회피 추가"). 푸시는 사용자가 하거나 요청 시.
- 세션을 마칠 때 반드시 커밋하고, 아래 "진행 상황 / 다음 작업"과 `Docs/ROADMAP.md` 체크를 갱신한 뒤 넘긴다.
- 씬·프리팹 변경은 Unity에서 컴파일 에러 없는지 확인 후 커밋.

## 진행 상황 / 다음 작업
- 망각의 심연 [일반 전투방 시안 v1](Docs/ConceptArt/TutorialMap-v1.png)과 [어두운 조명 시안 v2](Docs/ConceptArt/TutorialMap-v2.png) 제작. 튜토리얼 몹 원화의 석재 표현과 붓질 참고. v2 기반 [석조 기둥 공통 원화](Docs/ConceptArt/TutorialPillar-v1.png) 제작. [Codex 기둥 모델](Docs/Models/Environment/TutorialPillar/Codex/TutorialPillar_Codex_v1.blend)과 정면·45도 렌더 제작. 높이 3.5m, 7,868삼각형, 천 고정, 절차적 재질. [Claude 기둥 모델](Docs/Models/Environment/TutorialPillar/Claude/TutorialPillar_Claude_v1.blend)과 정면·45도 렌더·원화 비교 시트 제작(Codex 결과물 미열람, 독립 제작). 높이 3.5m, 약 12,500삼각형(석재 10,280·천 2,244), 석재·천 2메시, 재질 3슬롯(석재·균열 홈·균열 발광), 석재 UV 펼침, 절차적 재질(Cycles 베벨·AO 사용이라 Unity 전 베이크 필요), 생성 스크립트 `scripts/`. 다음은 두 버전 비교 후 채택본 재질 베이크·Unity 적용.
- C드라이브의 프로젝트 중복본·임시 파일 정리 완료. 이후 렌더 프레임과 대용량 임시 파일은 D드라이브의 프로젝트 밖에 우선 저장한다.
- Claude·Codex 공통 리깅·애니메이션 절차 정리 완료. 다음 제작부터 참고 영상 직접 조사·프레임 분석과 45도 쿼터뷰 렌더링·수정·재검증을 적용한다. 재내보내기 설정은 [지난 작업 이력](Docs/WORK_HISTORY.md) 참고.
- 튜토리얼 방 연결·보상·보스전·재시작 구현. 다음은 충격파 회피 난이도와 상자 파괴 후 동선 확인 → 샷건·카타나와 계열 강화.
- 주인공 [모션 v2](Docs/Models/Player/Player_Motion_v2.blend) Unity 적용 완료(Generic 25클립, 상체 마스크에서 코트 제외). 권총 양손·단검 역수, 공격 중 자유 이동 유지. 직접 조작으로 발 미끄러짐·코트 관통·상하체 혼합 확인 필요.
- 망각자 Unity 적용 완료. 발 미끄러짐·천 관통 확인과 전용 이펙트 작업 남음.
- 사수형·돌격형 Unity 적용 완료. `Assets/Art/Models/Enemies/사수형`·`돌격형`에 FBX(Generic)·재질·컨트롤러, 프리팹 Model 자식(y -1, 180도)에 EnemyAnimator. 사수형 발사 0.7초/전체 1.9초, FirePoint를 손바닥(0.15, 0.29, 0.57)으로 이동. 돌격형은 EnemyAnimator 분할 공격(Windup→Charge→Recover, 돌진 클립은 EnemyAttackBase.ExpectedDuration에 맞춤). 플레이 모드에서 발사 프레임·탄 명중, 돌진 7m 0.44초·벽 충돌 시 회복 전환, 피격·사망·풀 반환 확인. 남은 것: 직접 조작으로 체감 확인, 전용 이펙트.
- 튜토리얼 보스 [리그·모션 v1과 연결 안내](Docs/Models/Enemies/튜토리얼보스/README.md) 제작 완료. 35본, 60fps 31클립과 Preview_TutorialBoss. 등 계단 좌우 분리, 4패턴·2페이즈·충돌·사망 검증. 보관용(Unity에는 Claude 버전 적용).
- 튜토리얼 보스는 Claude 버전으로 Unity 적용. `Assets/Art/Models/Enemies/튜토리얼보스/`에 FBX(Generic 32클립)·M_Enemy_TutorialBoss·컨트롤러(Locomotion/Locomotion_P2 + 패턴 상태, Stairs 레이어는 계단 4뼈 마스크로 Stairs_P2 덮어쓰기). TutorialBossAttack이 OnMotion(단계, 시간)을 보내고 Model의 TutorialBossAnimator(EnemyAnimator 상속)가 인스펙터 표로 상태·회복 클립을 골라 단계 시간에 맞춰 재생. 임시 body 회전 제거, 2페이즈 첫 진입 시 공격 대신 포효(enrageTime). 플레이 모드에서 내려찍기 2·3연타, 휩쓸기 역회전, 돌진 충돌 기절, 도약 충격파, 포효·계단 레이어 확인. 남은 것: 보스 처치 즉시 클리어 화면(timeScale 0)이라 사망 모션이 멈춤, 직접 조작 체감·발 미끄러짐, 전용 이펙트. Codex 버전은 Docs에 보관만.
- ProjectSettings의 TimeManager·UnityConnectSettings 자동 변경은 커밋에서 제외 중.
