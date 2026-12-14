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
- 토큰 절약: 필요한 파일만 읽고, 설명은 짧게.

## 리깅 규칙
- 모든 모델은 리깅 전에 부위별 재질과 움직임을 살펴 뼈 배치와 가중치를 정한다.
- 가면·갑옷판·금속 장식처럼 단단한 부품은 조각별로 기준 뼈에 고정해 크기와 형태를 유지한다. 관절과 근육은 굽힐 때 부피가 자연스럽게 유지되도록 가중치를 나눈다.
- 천·머리카락은 고정되는 부분과 늘어지는 부분을 구분한다. 끝부분은 몸의 움직임에 조금 늦게 따라오고 멈춘 뒤 자연스럽게 가라앉도록 한다.
- 리깅 후 큰 동작과 모션 전환을 재생해 단단한 부품의 울렁임, 관절 눌림, 천의 늘어짐과 관통을 확인하고 보정한다.

## 인수인계 규칙
- Claude와 Codex는 기획 관련 작업 전에 `Docs/GAME_DESIGN.md`의 해당 부분을 읽는다. 기획이 바뀌면 기획서와 이 요약을 함께 갱신한다. 아이디어와 미정 사항은 확정 전에 사용자에게 묻는다.
- git: 작업 브랜치 `Roguelite_Proto`, main에 머지. 커밋 작성자 `HAL_KJW`. 커밋 메시지는 짧은 한국어(예: "달리기, 회피 추가"). 푸시는 사용자가 하거나 요청 시.
- 세션을 마칠 때 반드시 커밋하고, 아래 "진행 상황 / 다음 작업"과 `Docs/ROADMAP.md` 체크를 갱신한 뒤 넘긴다.
- 씬·프리팹 변경은 Unity에서 컴파일 에러 없는지 확인 후 커밋.

## 진행 상황 / 다음 작업
- 튜토리얼 [사수형·돌격형·보스 4면도](Docs/ConceptArt/Tutorial-Tripo-Codex-v1) Codex 비교 시안 제작. 폴더별 00은 전체 시트, 01~04는 Tripo용 개별 PNG. 사수형 구체는 제외. 다음은 시안 비교 후 선택한 안으로 모델 생성 및 후광·뒷다리·계단 확인.
- 주인공 모션 v2 Unity 적용 완료. `Assets/Art/Models/Player/`: Player.fbx(Generic, 클립 25개, 임시 장비 Pistol_Preview·Dagger_Preview 포함), M_Player(URP Lit, Mask.png로 금속·거칠기), M_Player_Fingers, Player.controller(Combat.controller 구조 그대로 복사 후 클립만 교체), Player_Upper.mask(Spine 아래, 코트 18본 제외). SampleScene의 Player/Combat을 교체(Bake Axis Conversion 때문에 Y 180도 회전 필요), PlayerCombatAnimator·HitFlash 참조 갱신. 기존 `Character Test Model` 에셋은 보관만.
- 휴머노이드는 리타깃 때 손 위치가 최대 8cm 어긋나서 Generic으로 변경. Blender와 비교해 손가락 끝·손 위치·코트 끝 거리가 0.1cm 단위로 일치. 플레이 모드에서 사격·단검 공격·교체·구르기·대시 상태 전환과 걷기 중 코트 움직임 확인. 남은 것: 직접 조작으로 발 미끄러짐·코트 관통·상하체 혼합 육안 확인.
- 주인공 재내보내기: Motion_v2.blend의 AW_Player_Motion 씬. Player_Rig이 숨김 상태라 내보내기 전 hide_set(False) 필요. Preview·QA 액션 제외, 무기 오브젝트는 애니메이션 제거 후 크기 1.95로 고정. Bake Axis Conversion 켬.
- 주인공 이동 모션 확정본 [모션 v2](Docs/Models/Player/Player_Motion_v2.blend) · [45도 비교 영상](Docs/Models/Player/Player_Gait_Compare_v2.mp4)(왼쪽 v1, 오른쪽 v2). 걷기·달리기 8방향씩 16개와 Preview_Player 수정. 골반을 높이고 디딤다리를 펴며 상체 숙임과 코트 들림을 줄였다. 정면 이동 시 무릎 최소 굽힘은 걷기 45→21도, 달리기 36→14도.
- 주인공 [전투 모션](Docs/Models/Player/Player_Motion_v1.blend) · [미리보기](Docs/Models/Player/Player_Preview.mp4). AW_Player_Motion 씬, 60fps. 기존 Combat.fbx의 이름·길이에 맞춘 제자리 클립 25개(기본 1, 걷기·달리기 각 8, 권총 5, 단검 3). Preview_Player 1~674프레임에서 이동 사격·장전·구르기·교체·대시·연속 공격 확인. 코트 18본 후속 움직임과 구르기 접지 보정. 장비는 임시 표시용. 다음은 Preview·QA·임시 장비 제외 후 Unity 적용, 상하체 혼합 시 손·코트 관통과 발 미끄러짐 확인.
- 주인공 [리깅본](Docs/Models/Player/Player_Rig_v1.blend) · [렌더](Docs/Models/Player/Player_Rig_v1.png). AW_Player_Rig 씬, 임시 2m, 70본(손가락 30·코트 18), 정점당 최대 4본. 엄지 외 8개 손가락 재구성(단색 피부), 코트와 허벅지 연결부를 위로 조정. 어깨·팔 붉은색 제거, 안감과 등 봉합선 유지. QA_Player_Flex(60fps) 23프레임 손 쥐기, 48 팔 뻗기, 96 걸음과 코트. 120프레임 수치 검증 완료. 다음은 전투 모션 적용 후 손 자세·코트 관통과 전환 확인, Unity 연동.
- 주인공 [Tripo 원본](Docs/Models/Player/Player_Tripo_v1.glb) 이동 및 [Blender 검사본](Docs/Models/Player/Player_Tripo_Inspect_v1.blend) 저장. AW_Player_Tripo 씬, 1m, 58,964삼각형, 2K 3장, 미리깅. 양손 엄지 외 네 손가락은 끝부분만 분리. 코트 밑단은 다리와 분리되며 허벅지 위쪽에서 연결. 어깨·팔 붉은색은 기본색에 포함. 다음은 손 보정과 코트 상단 점검 후 리깅. 안감·등 봉합선과 어깨 색은 구분한다.
- 주인공 모델링은 A안 그래픽 노블풍으로 진행. [Tripo용 4면도](Docs/ConceptArt/주인공/Tripo-A-v1) 제작 완료. 장비를 제외한 빈손 A포즈. 다음은 생성된 모델의 손·코트·다리 분리 상태와 등 봉합선 확인 후 리깅.
- 주인공 [롱코트 화풍 비교](Docs/ConceptArt/주인공/Player-Style-ABC-v1.png) 제작. A 그래픽 노블, B 셀 애니메이션, C 손채색 3D풍. 같은 의상으로 전신과 쿼터뷰 뒷모습을 비교한 원화다. 다음은 화풍과 외형 선택 후 모델링용 4면도 제작.
- 주인공 [검은 롱코트 2차 시안](Docs/ConceptArt/주인공/Player-Longcoat-v2.png) 제작. 사용자는 첫 의상 시안의 인상과 비율, 몬스터 원화의 화풍을 선호한다. 과장된 감정 연출과 극단적인 흑백 데포르메는 피한다. 다음은 롱코트 전후면과 쿼터뷰 검토 후 외형 확정.
- 주인공 [의상 3안과 쿼터뷰](Docs/ConceptArt/주인공/Player-Designs-v1.png), [롱코트 표정 시안](Docs/ConceptArt/주인공/Player-Expressions-v1.png) 제작. 검은 롱코트·붉은 재킷·잿빛 망토, 40대 초반 외모와 붉은 실팔찌는 후보. 다음은 사용자와 외형을 정한 뒤 모델링용 4면도 제작.
- 망각자 Unity 적용 완료. Motion_v1.blend → `Assets/Art/Models/Enemies/망각자/Enemy_Melee.fbx`(Generic, 클립 Idle·Chase·Strike·Hit·Death), M_Enemy_Melee(URP Lit, 금속·거칠기는 Mask.png로 변환), Enemy_Melee.controller(Locomotion 블렌드 Speed 0~3.5, Strike는 AttackSpeed 배속). Enemy_Melee 프리팹의 Model 자식(y -1, 180도 회전)에 EnemyAnimator. 기존 캡슐 렌더러는 끄고 판정 유지.
- 타이밍: Strike 타격 0.6초 = windupTime, 나머지 0.8초 = recoverTime. 예고·회복 시간이 바뀌면 재생 속도가 자동으로 맞춰짐. 사망 시 콜라이더·에이전트 끄고 OnDied 즉시, 1.6초 뒤 풀 반환(EnemyAnimator의 Death Duration). 체력바는 사망 즉시 숨김. HitFlash는 텍스처 재질용 Emission Intensity 추가.
- 플레이 모드 확인: 연속 공격 시 타격 프레임 0.59~0.60초, 이동 중 피격 모션, 사망 모션 후 풀 반환·재사용, 컴파일 에러 없음. 남은 것: 발 미끄러짐·천 관통 육안 확인, 이펙트는 미작업.
- Blender 재내보내기: D:/Blender/blender.exe 배경 모드로 Motion_v1.blend의 AW_Melee_Motion 씬에서 AW_Melee_Rig·Melee_Skin만, Preview·QA 액션 제외, 모든 액션 베이크, 리프 본 없음. Unity 임포터에서 Bake Axis Conversion 켬.
- 망각자 가면 수정 확인 후 부위별 리깅 규칙 추가. 다음 모델부터 부위별 변형 범위를 먼저 정하고 동작과 전환을 검증한다.
- 망각자 리깅본과 모션본의 가면·가장자리 292정점을 Head에 100% 고정하고 후드 경계 가중치 보정. 527프레임에서 흰색·청색 가면 정점의 머리 기준 변위 0.002mm 미만 확인. 다음은 Unity 적용 후 가면과 천의 변형 확인.
- 망각자 [Blender 모션](Docs/Models/Enemies/망각자/Enemy_Melee_Motion_v1.blend) → AW_Melee_Motion 씬, 60fps. 대기·추격·공격·피격·사망 5개와 [연결 미리보기](Docs/Models/Enemies/망각자/Enemy_Melee_Preview.mp4) 제작. [프레임 안내](Docs/ConceptArt/망각자/README.md). 다음은 Unity에서 이동 속도와 공격 판정을 맞추고, 사망 시 즉시 풀로 반환하는 구조에서 애니메이션 표시 방법 결정. 아직 Unity 미적용.
- [망각자 리깅본](Docs/Models/Enemies/망각자/Enemy_Melee_Rig_v1.blend) → AW_Melee_Rig 씬. 프리팹 충돌체 기준 임시 2m, 14,846정점·29,852삼각형. FK 31본(천 9개 포함), 정점당 최대 4본. 기본 자세로 저장. QA_Melee_Flex 액션으로 양팔·무릎·천 테스트.
- [망각자 비교 파일](Docs/Models/Enemies/망각자/TutorialMelee-Compare-v1.blend)에서 AW_Tripo와 AW_Melee 씬 전환. Tripo 원본은 1m, 29,852삼각형, 2K 3장, 발광 채널·리깅 없음.
- [망각자 자료](Docs/ConceptArt/망각자) 정리 완료. 삼면도(00)와 Tripo용 4장(01~04)을 한 폴더에 보관. 앞·왼쪽·뒷면은 삼면도에서 분리하고 오른쪽은 새로 생성.
- 근접형 ‘망각자’(가칭) [삼면도](Docs/ConceptArt/망각자/00-Turnaround-v1.png) 기반 [Blender 초안](Docs/TutorialMelee-v1.blend) 제작. AW_Melee 씬, 임시 높이 2.44m, 16,762삼각형. [렌더](Docs/ConceptArt/TutorialMelee-Model-v1.png)와 쿼터뷰 확인. 비교용으로 보관.
- 튜토리얼 [일반 적 3종](Docs/ConceptArt/TutorialEnemies-v1.png)·[보스](Docs/ConceptArt/TutorialBoss-v1.png) 1차 시안 제작. 흰 가면과 푸른 균열을 공유한다. 다음은 쿼터뷰 실루엣과 보스의 등 계단을 검토한 뒤 외형·크기 확정. 그림 속 크기는 임시다.
- 기획서에 튜토리얼 ‘망각의 심연’과 허브, 불타는 폐공장·수몰된 미술관·얼어붙은 병원·붕괴하는 고층 빌딩 시안 기록. 포탈 수·순서와 세부 설정은 미정. 다음 아트 작업은 튜토리얼 배경과 일반 적 3종·보스의 외형 방향 확정.
- 2페이즈 도약은 착지 즉시 충격파 시작, 최대 반경 9m. 방 4종 상자 40개 체력 30 → 1. 플레이 모드에서 일반 적 3종·보스 4패턴·충격파·플레이어 탄환의 상자 파괴와 충격파 중복 피해 방지 확인.
- 보스전 바로가기 추가. 플레이 모드에서 F8 입력으로 일반 적·탄환 정리 후 보스 1마리 등장, 일시정지·보스방 중 입력 무시, 재시작 후 첫 방 복귀 확인.
- 2페이즈 도약 충격파는 밝은 고리와 함께 퍼진다. 보스 프리팹의 TutorialBossAttack에서 최대 반경, 자식 Shockwave의 ExpandingShockwave에서 속도·두께, FX_Shockwave에서 색·잔광 조절. 플레이 모드에서 접촉 1회, 무적 통과, 범위 밖, 사망 시 제거 확인.
- 튜토리얼 보스 단독전 구현. Enemy_TutorialBoss 데이터(임시 이름·체력 800), 동명 프리팹의 TutorialBossAttack(4패턴·절반 이하 강화·돌진 충돌 시 넘어짐), HUD/BossHealth(이름·현재/최대 체력). 공통 그로기 없음. 정식 외형·이름과 이면세계의 정체는 미정.
- 플레이 모드에서 방 이동과 패턴을 직접 호출해 보스 입장, 두 페이즈, 체력바, 즉시 클리어, 사망·재시작 확인. 일반 방부터 직접 조작하는 밸런스 테스트는 남음.
- (이전, v2로 교체됨) Unity 연동: SampleScene의 Player/Combat에 `Assets/Character Test Model/Combat.fbx`(Humanoid) 적용. PlayerCombatAnimator가 실제 속도와 장비·회피 이벤트로 Combat.controller의 하체·상체(Upper.mask)·회피를 제어. 기존 Body와 Gun은 렌더러만 끄고 판정 유지. 모델 렌더러는 Player 레이어로 NavMesh에서 제외.
- 플레이 모드 확인: 이동 사격·단검 공격 중 속도 5, 달리며 사격 8. 장전·교체·구르기·대시 확인. 임시 모델이라 손과 코트, 발 미끄러짐은 정식 모델 교체 때 보정.
- 전투 모션 원본: `Docs/PlayerCombatTest.blend` → AW_Combat 씬(60fps). 1~500 권총, 501~880 단검, 이후 8방향 이동. 장비는 표시용 임시 모델.
- 확정 기획: 권총 양손, 단검 역수·단일 공격 반복. 양쪽 모두 공격 중 자유 이동, 이동속도 유지.
- 초기 테스트: `Docs/PlayerMotionTest.blend`의 AbyssWalker_Test 씬에서 기본 동작 5종 재생 가능. 원본은 `Assets/Character Test Model/AbyssWalker_Player_Test.glb`.
- 완료(프로토타입): 무기 2슬롯+교체 스킬, 달리기·회피, 적 3종 AI, 방·웨이브, 보상 3택, 던전 방 연결+문 선택(Dungeon_Tutorial: 전투방 4 + Room_Final), 사망 시 재시작.
- 다음: 즉시 퍼지는 충격파의 회피 난이도와 상자 파괴 후 전투 동선 확인 → 샷건·카타나와 계열 강화.
- 메모: ProjectSettings의 TimeManager/UnityConnectSettings 변경은 미커밋 상태(에디터 자동 변경).
