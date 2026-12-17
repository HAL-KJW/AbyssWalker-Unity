# 이전 작업 이력

현재 상태와 다음 작업은 [인수인계](../AGENTS.md) 기준이다. 아래 기록은 작업 당시의 내용이다.

## 튜토리얼 보스 사망 모션 멈춤 수정 · 2026-12-17

- SampleScene 플레이 모드에서 가상 키보드 F8로 재현했다. 보스 체력을 런타임 피해로 800에서 1로 줄인 뒤 공격 예고 중 플레이어 풀의 탄환으로 마지막 1 피해를 줬다.
- 수정 전 `before6.log` 7905프레임에 OnDied → 방 완료 → Cleared가 이어졌다. timeScale이 0이 되어 Death 전환 진행률이 0에서 멈추고 풀 반환 대기도 끝나지 않았다.
- DungeonManager가 최종 방 여부를 전달한다. RoomController는 최종 보스만 풀 반환 직후 OnDeathFinished로 처리한다. 나머지는 OnDied로 진행한다. 기존 Dead 진입, 공격 취소, 충돌·이동 해제와 프리팹 설정(Death 3초, 반환 3.2초)은 유지했다.
- 수정 후 `final.log` 852프레임 최종 방 진입 → 923 보스 등장 → 1011 처치·Dead·Agent와 Collider 꺼짐 → 1192 Death 진행률 1.003 → 1204 보스 비활성·풀 사용 수 0·결과창 꺼짐 → 같은 프레임 클리어 화면·timeScale 0. 사망과 던전 완료 각 1회. `restartFinal.log` 2332 재시작 버튼 호출 → 2333 첫 방 Playing·timeScale 1·결과창 꺼짐.
- `pause.log` 2592~2639프레임 일시정지 중 Death 진행률 0.338 유지 → 2640 재개 → 2751 반환 후 클리어. `normal.log` Room_A에서 일반 적 3종에 TakeDamage로 피해를 줬다. 3웨이브 후 3209프레임 보상·출구 즉시 활성화 → 3284 총 12명 반환 완료. 플레이어를 트리거로 옮겨 E 입력과 카드 버튼으로 3택 보상 선택 → Exit1 → 3360 Room_B 전투. `gameOverRestart.log` 3953 사망 화면에서 재시작 → 3954 첫 방 복귀.
- 첫 재시험은 플레이 진입과 재컴파일이 겹쳐 싱글턴 참조가 비고 오류가 발생해 제외했다. 컴파일과 도메인 재로드가 끝난 뒤 플레이 모드를 다시 시작해 검증했다. 최종 실행과 종료 후 콘솔 오류 0건. 로그는 `D:\AW_Temp\BossDeath_20261217_1422`에 있다.

## 망각의 심연 샘플 방 v2 · 2026-12-17

- [Blender v2와 Unity 검증](Models/Environment/TutorialMap/Codex/README.md). 원본 40×40m 판석, 6×24m 다리, 기둥과 석문 배치를 유지했다. Blender에서 원경·절벽 파손과 소실을 조정하고 중앙·다리 3,446점에서 바닥 누락과 가림이 없음을 확인했다.
- Room_A 원본과 Dungeon_Tutorial 목록을 유지했다. 별도 Room_OblivionV2에서 기존 Room_A 전투 데이터와 문·보상·적 풀을 재사용한다. 에디터에서 첫 전투 중 F7을 누르면 이전 적과 투사체를 정리하고 다리에서 시작한다. 클리어 후와 다음 방에서는 F7이 동작하지 않는다.
- 전투 중 적 4마리가 있던 방에서 F7 전환 후 대기 상태의 적은 0마리였다. 가상 키보드와 마우스로 사격 60회, 단검 10회, 교체 2회, 구르기 8회, 대시 1회, 석함 2개 파괴와 경로 복원, 보상 3택 클릭을 확인했다. 출구에 표시된 회복 보상이 Room_B로 전달됐다. F8 보스 이동 후 강화 1개가 유지됐다. 별도 실행에서 Room_A·C로도 이어졌다.
- Unity 검사에서 누락된 스크립트·메시·재질과 셰이더 오류가 없었다. 에디터 검증 자료는 `D:\AW_Temp\OblivionV2_20261217`에 있다. 임시 생성·검사 코드는 프로젝트에서 뺐다.
- C에 남았던 이 프로젝트의 파일 56개(43,591,305바이트)를 `D:\AbyssWalker_Archive\From_C_20261216`에 복사했다. SHA-256 대조 후 C 사본만 삭제했다. 경로와 해시는 같은 폴더의 files.csv에 있다.

### 수정과 재검증

- 바닥 전체를 한 번에 구울 때 GPU 메모리가 부족했다. 바닥 16구역과 다리 4구역으로 나눠 베이크하고 겹치는 여백을 잘라 합쳤다. 45도 전경과 실제 전투 카메라로 경계를 확인했다.
- Unity 원경이 밝고 기둥 끝에서 안개가 끊겼다. 깊이가 서로 다른 면이 같은 시선에서 다른 안개 위치를 읽었다. 같은 높이에 투영하고 밝고 어두운 영역을 나눠 조절했다. 오른쪽 원경의 평균 밝기가 47.3에서 22.9로 바뀌었다. Blender는 24.0이었다.
- 벽을 넓히자 외곽 NavMesh 표본이 136개에서 206개로 늘었다. 바닥만 축소해도 계단 받침 안쪽에 24개가 남았다. 40m 바닥을 유지하고 외벽과 받침 7곳에 NavMeshModifierVolume을 넣었다. 대기·전투·클리어에서 외곽 경로와 벽 내부 중복은 0개였다. 전투부터는 닫힌 입구 밖 다리만 분리됐다.

## 튜토리얼 4면도
- 튜토리얼 [사수형·돌격형·보스 4면도](ConceptArt/Tutorial-Tripo-Codex-v1) Codex 비교 시안 제작. 폴더별 00은 전체 시트, 01~04는 Tripo용 개별 PNG. 사수형 구체는 제외. 다음은 시안 비교 후 선택한 안으로 모델 생성 및 후광·뒷다리·계단 확인.

## 주인공 모델과 Unity 적용
- 주인공 모션 v2 Unity 적용 완료. `Assets/Art/Models/Player/`: Player.fbx(Generic, 클립 25개, 임시 장비 Pistol_Preview·Dagger_Preview 포함), M_Player(URP Lit, Mask.png로 금속·거칠기), M_Player_Fingers, Player.controller(Combat.controller 구조 그대로 복사 후 클립만 교체), Player_Upper.mask(Spine 아래, 코트 18본 제외). SampleScene의 Player/Combat을 교체(Bake Axis Conversion 때문에 Y 180도 회전 필요), PlayerCombatAnimator·HitFlash 참조 갱신. 기존 `Character Test Model` 에셋은 보관만.
- 휴머노이드는 리타깃 때 손 위치가 최대 8cm 어긋나서 Generic으로 변경. Blender와 비교해 손가락 끝·손 위치·코트 끝 거리가 0.1cm 단위로 일치. 플레이 모드에서 사격·단검 공격·교체·구르기·대시 상태 전환과 걷기 중 코트 움직임 확인. 남은 것: 직접 조작으로 발 미끄러짐·코트 관통·상하체 혼합 육안 확인.
- 주인공 재내보내기: Motion_v2.blend의 AW_Player_Motion 씬. Player_Rig이 숨김 상태라 내보내기 전 hide_set(False) 필요. Preview·QA 액션 제외, 무기 오브젝트는 애니메이션 제거 후 크기 1.95로 고정. Bake Axis Conversion 켬.
- 주인공 이동 모션 확정본 [모션 v2](Models/Player/Player_Motion_v2.blend) · [45도 비교 영상](Models/Player/Player_Gait_Compare_v2.mp4)(왼쪽 v1, 오른쪽 v2). 걷기·달리기 8방향씩 16개와 Preview_Player 수정. 골반을 높이고 디딤다리를 펴며 상체 숙임과 코트 들림을 줄였다. 정면 이동 시 무릎 최소 굽힘은 걷기 45→21도, 달리기 36→14도.
- 주인공 [전투 모션](Models/Player/Player_Motion_v1.blend) · [미리보기](Models/Player/Player_Preview.mp4). AW_Player_Motion 씬, 60fps. 기존 Combat.fbx의 이름·길이에 맞춘 제자리 클립 25개(기본 1, 걷기·달리기 각 8, 권총 5, 단검 3). Preview_Player 1~674프레임에서 이동 사격·장전·구르기·교체·대시·연속 공격 확인. 코트 18본 후속 움직임과 구르기 접지 보정. 장비는 임시 표시용. 다음은 Preview·QA·임시 장비 제외 후 Unity 적용, 상하체 혼합 시 손·코트 관통과 발 미끄러짐 확인.
- 주인공 [리깅본](Models/Player/Player_Rig_v1.blend) · [렌더](Models/Player/Player_Rig_v1.png). AW_Player_Rig 씬, 임시 2m, 70본(손가락 30·코트 18), 정점당 최대 4본. 엄지 외 8개 손가락 재구성(단색 피부), 코트와 허벅지 연결부를 위로 조정. 어깨·팔 붉은색 제거, 안감과 등 봉합선 유지. QA_Player_Flex(60fps) 23프레임 손 쥐기, 48 팔 뻗기, 96 걸음과 코트. 120프레임 수치 검증 완료. 다음은 전투 모션 적용 후 손 자세·코트 관통과 전환 확인, Unity 연동.
- 주인공 [Tripo 원본](Models/Player/Player_Tripo_v1.glb) 이동 및 [Blender 검사본](Models/Player/Player_Tripo_Inspect_v1.blend) 저장. AW_Player_Tripo 씬, 1m, 58,964삼각형, 2K 3장, 미리깅. 양손 엄지 외 네 손가락은 끝부분만 분리. 코트 밑단은 다리와 분리되며 허벅지 위쪽에서 연결. 어깨·팔 붉은색은 기본색에 포함. 다음은 손 보정과 코트 상단 점검 후 리깅. 안감·등 봉합선과 어깨 색은 구분한다.
- 주인공 모델링은 A안 그래픽 노블풍으로 진행. [Tripo용 4면도](ConceptArt/주인공/Tripo-A-v1) 제작 완료. 장비를 제외한 빈손 A포즈. 다음은 생성된 모델의 손·코트·다리 분리 상태와 등 봉합선 확인 후 리깅.
- 주인공 [롱코트 화풍 비교](ConceptArt/주인공/Player-Style-ABC-v1.png) 제작. A 그래픽 노블, B 셀 애니메이션, C 손채색 3D풍. 같은 의상으로 전신과 쿼터뷰 뒷모습을 비교한 원화다. 다음은 화풍과 외형 선택 후 모델링용 4면도 제작.
- 주인공 [검은 롱코트 2차 시안](ConceptArt/주인공/Player-Longcoat-v2.png) 제작. 사용자는 첫 의상 시안의 인상과 비율, 몬스터 원화의 화풍을 선호한다. 과장된 감정 연출과 극단적인 흑백 데포르메는 피한다. 다음은 롱코트 전후면과 쿼터뷰 검토 후 외형 확정.
- 주인공 [의상 3안과 쿼터뷰](ConceptArt/주인공/Player-Designs-v1.png), [롱코트 표정 시안](ConceptArt/주인공/Player-Expressions-v1.png) 제작. 검은 롱코트·붉은 재킷·잿빛 망토, 40대 초반 외모와 붉은 실팔찌는 후보. 다음은 사용자와 외형을 정한 뒤 모델링용 4면도 제작.

## 망각자
- 망각자 Unity 적용 완료. Motion_v1.blend → `Assets/Art/Models/Enemies/망각자/Enemy_Melee.fbx`(Generic, 클립 Idle·Chase·Strike·Hit·Death), M_Enemy_Melee(URP Lit, 금속·거칠기는 Mask.png로 변환), Enemy_Melee.controller(Locomotion 블렌드 Speed 0~3.5, Strike는 AttackSpeed 배속). Enemy_Melee 프리팹의 Model 자식(y -1, 180도 회전)에 EnemyAnimator. 기존 캡슐 렌더러는 끄고 판정 유지.
- 타이밍: Strike 타격 0.6초 = windupTime, 나머지 0.8초 = recoverTime. 예고·회복 시간이 바뀌면 재생 속도가 자동으로 맞춰짐. 사망 시 콜라이더·에이전트 끄고 OnDied 즉시, 1.6초 뒤 풀 반환(EnemyAnimator의 Death Duration). 체력바는 사망 즉시 숨김. HitFlash는 텍스처 재질용 Emission Intensity 추가.
- 플레이 모드 확인: 연속 공격 시 타격 프레임 0.59~0.60초, 이동 중 피격 모션, 사망 모션 후 풀 반환·재사용, 컴파일 에러 없음. 남은 것: 발 미끄러짐·천 관통 육안 확인, 이펙트는 미작업.
- Blender 재내보내기: D:/Blender/blender.exe 배경 모드로 Motion_v1.blend의 AW_Melee_Motion 씬에서 AW_Melee_Rig·Melee_Skin만, Preview·QA 액션 제외, 모든 액션 베이크, 리프 본 없음. Unity 임포터에서 Bake Axis Conversion 켬.
- 망각자 가면 수정 확인 후 부위별 리깅 규칙 추가. 다음 모델부터 부위별 변형 범위를 먼저 정하고 동작과 전환을 검증한다.
- 망각자 리깅본과 모션본의 가면·가장자리 292정점을 Head에 100% 고정하고 후드 경계 가중치 보정. 527프레임에서 흰색·청색 가면 정점의 머리 기준 변위 0.002mm 미만 확인. 다음은 Unity 적용 후 가면과 천의 변형 확인.
- 망각자 [Blender 모션](Models/Enemies/망각자/Enemy_Melee_Motion_v1.blend) → AW_Melee_Motion 씬, 60fps. 대기·추격·공격·피격·사망 5개와 [연결 미리보기](Models/Enemies/망각자/Enemy_Melee_Preview.mp4) 제작. [프레임 안내](ConceptArt/망각자/README.md). 다음은 Unity에서 이동 속도와 공격 판정을 맞추고, 사망 시 즉시 풀로 반환하는 구조에서 애니메이션 표시 방법 결정. 아직 Unity 미적용.
- [망각자 리깅본](Models/Enemies/망각자/Enemy_Melee_Rig_v1.blend) → AW_Melee_Rig 씬. 프리팹 충돌체 기준 임시 2m, 14,846정점·29,852삼각형. FK 31본(천 9개 포함), 정점당 최대 4본. 기본 자세로 저장. QA_Melee_Flex 액션으로 양팔·무릎·천 테스트.
- [망각자 비교 파일](Models/Enemies/망각자/TutorialMelee-Compare-v1.blend)에서 AW_Tripo와 AW_Melee 씬 전환. Tripo 원본은 1m, 29,852삼각형, 2K 3장, 발광 채널·리깅 없음.
- [망각자 자료](ConceptArt/망각자) 정리 완료. 삼면도(00)와 Tripo용 4장(01~04)을 한 폴더에 보관. 앞·왼쪽·뒷면은 삼면도에서 분리하고 오른쪽은 새로 생성.
- 근접형 ‘망각자’(가칭) [삼면도](ConceptArt/망각자/00-Turnaround-v1.png) 기반 [Blender 초안](TutorialMelee-v1.blend) 제작. AW_Melee 씬, 임시 높이 2.44m, 16,762삼각형. [렌더](ConceptArt/TutorialMelee-Model-v1.png)와 쿼터뷰 확인. 비교용으로 보관.

## 던전과 적 컨셉
- 튜토리얼 [일반 적 3종](ConceptArt/TutorialEnemies-v1.png)·[보스](ConceptArt/TutorialBoss-v1.png) 1차 시안 제작. 흰 가면과 푸른 균열을 공유한다. 다음은 쿼터뷰 실루엣과 보스의 등 계단을 검토한 뒤 외형·크기 확정. 그림 속 크기는 임시다.
- 기획서에 튜토리얼 ‘망각의 심연’과 허브, 불타는 폐공장·수몰된 미술관·얼어붙은 병원·붕괴하는 고층 빌딩 시안 기록. 포탈 수·순서와 세부 설정은 미정. 다음 아트 작업은 튜토리얼 배경과 일반 적 3종·보스의 외형 방향 확정.

## 보스전
- 2페이즈 도약은 착지 즉시 충격파 시작, 최대 반경 9m. 방 4종 상자 40개 체력 30 → 1. 플레이 모드에서 일반 적 3종·보스 4패턴·충격파·플레이어 탄환의 상자 파괴와 충격파 중복 피해 방지 확인.
- 보스전 바로가기 추가. 플레이 모드에서 F8 입력으로 일반 적·탄환 정리 후 보스 1마리 등장, 일시정지·보스방 중 입력 무시, 재시작 후 첫 방 복귀 확인.
- 2페이즈 도약 충격파는 밝은 고리와 함께 퍼진다. 보스 프리팹의 TutorialBossAttack에서 최대 반경, 자식 Shockwave의 ExpandingShockwave에서 속도·두께, FX_Shockwave에서 색·잔광 조절. 플레이 모드에서 접촉 1회, 무적 통과, 범위 밖, 사망 시 제거 확인.
- 튜토리얼 보스 단독전 구현. Enemy_TutorialBoss 데이터(임시 이름·체력 800), 동명 프리팹의 TutorialBossAttack(4패턴·절반 이하 강화·돌진 충돌 시 넘어짐), HUD/BossHealth(이름·현재/최대 체력). 공통 그로기 없음. 정식 외형·이름과 이면세계의 정체는 미정.
- 플레이 모드에서 방 이동과 패턴을 직접 호출해 보스 입장, 두 페이즈, 체력바, 즉시 클리어, 사망·재시작 확인. 일반 방부터 직접 조작하는 밸런스 테스트는 남음.

## 초기 주인공 테스트
- (이전, v2로 교체됨) Unity 연동: SampleScene의 Player/Combat에 `Assets/Character Test Model/Combat.fbx`(Humanoid) 적용. PlayerCombatAnimator가 실제 속도와 장비·회피 이벤트로 Combat.controller의 하체·상체(Upper.mask)·회피를 제어. 기존 Body와 Gun은 렌더러만 끄고 판정 유지. 모델 렌더러는 Player 레이어로 NavMesh에서 제외.
- 플레이 모드 확인: 이동 사격·단검 공격 중 속도 5, 달리며 사격 8. 장전·교체·구르기·대시 확인. 임시 모델이라 손과 코트, 발 미끄러짐은 정식 모델 교체 때 보정.
- 전투 모션 원본: `Docs/PlayerCombatTest.blend` → AW_Combat 씬(60fps). 1~500 권총, 501~880 단검, 이후 8방향 이동. 장비는 표시용 임시 모델.
- 확정 기획: 권총 양손, 단검 역수·단일 공격 반복. 양쪽 모두 공격 중 자유 이동, 이동속도 유지.
- 초기 테스트: `Docs/PlayerMotionTest.blend`의 AbyssWalker_Test 씬에서 기본 동작 5종 재생 가능. 원본은 `Assets/Character Test Model/AbyssWalker_Player_Test.glb`.

## 프로토타입
- 완료(프로토타입): 무기 2슬롯+교체 스킬, 달리기·회피, 적 3종 AI, 방·웨이브, 보상 3택, 던전 방 연결+문 선택(Dungeon_Tutorial: 전투방 4 + Room_Final), 사망 시 재시작.
- 다음: 즉시 퍼지는 충격파의 회피 난이도와 상자 파괴 후 전투 동선 확인 → 샷건·카타나와 계열 강화.
- 메모: ProjectSettings의 TimeManager/UnityConnectSettings 변경은 미커밋 상태(에디터 자동 변경).

## 사수형·돌격형
- 돌격형 [리깅](Models/Enemies/돌격형/Enemy_Charger_Rig_v1.blend)·[도약 모션 v2](Models/Enemies/돌격형/Enemy_Charger_Motion_v2.blend)·[영상](Models/Enemies/돌격형/Enemy_Charger_Preview_v2.mp4). 낮게 한 번 도약해 앞발부터 착지. [클립 안내](Models/Enemies/돌격형/README.md).
- 사수형 [Rig_v1](Models/Enemies/사수형/Enemy_Ranged_Rig_v1.blend)·[Motion_v1](Models/Enemies/사수형/Enemy_Ranged_Motion_v1.blend)·[미리보기](Models/Enemies/사수형/Enemy_Ranged_Preview.mp4). 후광 분리, 42본, 60fps 5클립.
- Unity 재내보내기: D:/Blender/blender.exe 배경 모드, Rig·Skin만 선택, Preview·Strike(돌격형)·PV 액션 제외, 리프 본 없음, FBX_SCALE_ALL, 모든 액션 베이크. 텍스처 RM(G 거칠기·B 금속) → Mask(R 금속·A 매끄러움).

## 2026-12-16 기둥 비교 및 캐릭터 연동 세부 기록
- 망각의 심연 [일반 전투방 시안 v1](ConceptArt/TutorialMap-v1.png)과 [어두운 조명 시안 v2](ConceptArt/TutorialMap-v2.png) 제작. 튜토리얼 몹 원화의 석재 표현과 붓질 참고. v2 기반 [석조 기둥 공통 원화](ConceptArt/TutorialPillar-v1.png) 제작. [Codex 기둥 모델](Models/Environment/TutorialPillar/Codex/TutorialPillar_Codex_v1.blend)과 정면·45도 렌더 제작. 높이 3.5m, 7,868삼각형, 천 고정, 절차적 재질. [Claude 기둥 모델](Models/Environment/TutorialPillar/Claude/TutorialPillar_Claude_v1.blend)과 정면·45도 렌더·원화 비교 시트 제작(Codex 결과물 미열람, 독립 제작). 높이 3.5m, 약 12,500삼각형(석재 10,280·천 2,244), 석재·천 2메시, 재질 3슬롯(석재·균열 홈·균열 발광), 석재 UV 펼침, 절차적 재질(Cycles 베벨·AO 사용이라 Unity 전 베이크 필요), 생성 스크립트 `scripts/`.
- 주인공 [모션 v2](Models/Player/Player_Motion_v2.blend) Unity 적용 완료(Generic 25클립, 상체 마스크에서 코트 제외). 권총 양손·단검 역수, 공격 중 자유 이동 유지. 직접 조작으로 발 미끄러짐·코트 관통·상하체 혼합 확인 필요.
- 사수형·돌격형 Unity 적용 완료. `Assets/Art/Models/Enemies/사수형`·`돌격형`에 FBX(Generic)·재질·컨트롤러, 프리팹 Model 자식(y -1, 180도)에 EnemyAnimator. 사수형 발사 0.7초/전체 1.9초, FirePoint를 손바닥(0.15, 0.29, 0.57)으로 이동. 돌격형은 EnemyAnimator 분할 공격(Windup→Charge→Recover, 돌진 클립은 EnemyAttackBase.ExpectedDuration에 맞춤). 플레이 모드에서 발사 프레임·탄 명중, 돌진 7m 0.44초·벽 충돌 시 회복 전환, 피격·사망·풀 반환 확인. 남은 것: 직접 조작으로 체감 확인, 전용 이펙트.
- 튜토리얼 보스 [리그·모션 v1과 연결 안내](Models/Enemies/튜토리얼보스/README.md) 제작 완료. 35본, 60fps 31클립과 Preview_TutorialBoss. 등 계단 좌우 분리, 4패턴·2페이즈·충돌·사망 검증. 보관용(Unity에는 Claude 버전 적용).
- 튜토리얼 보스는 Claude 버전으로 Unity 적용. `Assets/Art/Models/Enemies/튜토리얼보스/`에 FBX(Generic 32클립)·M_Enemy_TutorialBoss·컨트롤러(Locomotion/Locomotion_P2 + 패턴 상태, Stairs 레이어는 계단 4뼈 마스크로 Stairs_P2 덮어쓰기). TutorialBossAttack이 OnMotion(단계, 시간)을 보내고 Model의 TutorialBossAnimator(EnemyAnimator 상속)가 인스펙터 표로 상태·회복 클립을 골라 단계 시간에 맞춰 재생. 임시 body 회전 제거, 2페이즈 첫 진입 시 공격 대신 포효(enrageTime). 플레이 모드에서 내려찍기 2·3연타, 휩쓸기 역회전, 돌진 충돌 기절, 도약 충격파, 포효·계단 레이어 확인. 남은 것: 보스 처치 즉시 클리어 화면(timeScale 0)이라 사망 모션이 멈춤, 직접 조작 체감·발 미끄러짐, 전용 이펙트. Codex 버전은 Docs에 보관만.

### 해결한 문제
- Codex 기둥 초안에서 돌 모서리를 자를 때 하단까지 잘렸다. 절단면을 임의 꼭짓점 대신 절단 방향의 가장 바깥점 기준으로 계산했다. 정면과 45도 렌더에서 하단이 이어지는 것을 확인했다.
