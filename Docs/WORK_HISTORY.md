# 이전 작업 이력

현재 상태와 다음 작업은 [인수인계](../AGENTS.md) 기준이다. 아래 기록은 작업 당시의 내용이다.

## 라이플·카타나 임시 소품
- [Blender 원본과 FBX](Models/Weapons/Prototype/README.md)를 모션 v2의 RightHand 장비 원점 기준으로 제작했다. 재열기에서 각 18개 메시와 2개 마커의 계층, 전체 크기와 끝점 좌표가 일치했다.
- FBX가 회색으로 보여 표시 색을 Principled BSDF 기본색에도 저장했다. 재수입한 기본색으로 45도 렌더에서 청록·붉은색을 확인했다. 검증본은 D:\AW_Temp\WeaponProps_20261224\Preview.png. Unity 적용과 장착 자세는 미검증이다.

## 튜토리얼 클리어 후 허브 입장

2026-12-24 · SampleScene 플레이 모드에서 가상 키보드와 테스트 무적, 런타임 피해로 확인했다. 기록은 `D:\AW_Temp\HubPortal_20261224`의 play.log, Portal.png, Hub.png에 있다.

- Dungeon_Tutorial의 Hub Portal에 [포탈 프리팹](../Assets/Preferbs/Hub/HubPortal.prefab)을 연결했다. 최종 방 클리어 때만 방 중앙에 생성한다. 일반 출구는 열린 문을 통과하면 이동하고 허브는 플레이어 본체가 트리거 안에서 E를 눌러야 이동한다. 포탈이 없는 던전은 기존 결과 화면을 쓴다.
- 일반 방 A에서 3웨이브 후 1600프레임 보상과 출구가 활성화됐다. 보상 위치로 옮겨 E 입력과 카드 버튼 호출 후 Exit1 트리거로 이동해 1632프레임 방 C에 들어갔다. 사망 화면에서 재시작 버튼을 호출해 첫 방 Playing과 시간 배율 1을 확인했다.
- 5710프레임 F7 샘플 → F8 보스방 → 5796 처치 → 6084 Death 진행률 1.001, 포탈 없음 → 6087 보스 비활성·클리어 1회·포탈 생성. 시간 배율 1 유지. 18.5m 밖에서 E를 눌러도 이동하지 않았다.
- W, W+A, A로 석함을 돌아 접근했다. 근처 안내가 뜬 뒤 E를 두 번 입력했다. 첫 입력으로 포탈을 끄고 방 전환 페이드를 재사용했다. 11269프레임 대홀 스폰 오차 0m, 카메라 화면 좌표 (0.50, 0.51). 페이드 1→0 후 대홀 1개, 기존 방·적·탄환·입장 포탈 0개. W로 탁자 앞 로컬 Z -2.15에서 멈추고 S로 -7.05까지 돌아왔다. 로컬 Y 1 유지. 컴파일·콘솔 오류 없음.
- 포탈 화면 확인 후 화살표와 글자 사이를 기준 해상도에서 18.5px로 넓혔다. [대홀](../Assets/Preferbs/Hub/Hub_Hall.prefab)에 기존 Spawn 참조와 방향만 추가했다. HubPreview는 독립 배치 검토용으로 유지한다. 현재는 같은 플레이어와 장비·체력·강화 상태를 유지하며 허브에서 새 런을 시작하는 기능은 없다.

## 임시 허브 배치

- HubPreview는 SampleScene의 플레이어와 카메라를 복사한 독립 씬이다. 던전·적·HUD는 제외했다. 시작 장비는 기존 권총과 단검이다. 라이플과 카타나 첫 지급은 기획에만 반영했다.
- Hub_Hall은 카메라에 맞춰 Y축 45도로 배치했다. 로컬 좌표에서 Spawn 아래에 씬의 Player가 있다. Records는 중앙, Weapons는 왼쪽 파랑, Permanent Upgrades는 오른쪽 초록, Portals는 안쪽 보라 4곳, Guide NPC는 입구 금색이다. 안내자와 각 시설은 자리 표시용이다.
- 확장 후 내부는 36×28m, 탁자는 6.08×3.3m, 양쪽 시설 중심은 X ±12m, 포탈 간격은 8m다. HubPreview Play에서 이동값을 넣어 입구 Z -11에서 탁자 앞 Z -2.15, 양쪽 시설 X ±9.55, 포탈 앞 Z 11.53까지 확인했다. 양옆과 뒤쪽 통로에서 높이 Y 1 유지, 카메라와 몸 중심 사이 충돌체 0건, 컴파일·콘솔 오류 없음. 전경은 촬영할 때만 카메라를 뒤로 옮겼다. D:\AW_Temp\Hub_20261224\HallLarge.png 참고.
- 초기 20×16m 배치에서 Play 중 InputReader에 이동값을 넣어 PlayerController와 Rigidbody로 이동했다. 입구 Z -6에서 탁자 앞 Z -1.60, 무기대 앞 Z -1.30, 강화대 왼쪽 X 4.20, 포탈 앞 Z 6.20에서 멈췄다. 양쪽 통로와 탁자 뒤를 지나며 높이 Y 1 유지, 카메라에서 몸 중심까지 가로막은 충돌체 0건. 컴파일 실패와 콘솔 오류 없음. 대표 화면은 D:\AW_Temp\Hub_20261224\Hall.png에 있다.

## 주인공 피격 Unity 적용

2026-12-24 · [피격 설정](GAME_DESIGN.md#플레이어-피격)과 [Unity용 FBX](../Assets/Art/Models/Player/Player_Hit_v1.fbx)를 적용했다. 이전 Blender 인계안의 강도·둔화 미정 사항은 아래 기준으로 확정했다.

- `IDamageable.TakeDamage`에 선택 인자 `HitStrength`를 추가했다. 일반 적의 공격 컴포넌트에서 Hit Strength를 설정한다. 근접·사수는 Light, 돌격형은 Heavy다. 사수 탄환은 풀에서 꺼낼 때 강도를 새로 받는다.
- `TutorialBossAttack`의 Slam Hit·Sweep Hit는 Light, Charge Hit·Landing Hit는 Heavy다. `ExpandingShockwave`의 Hit Strength는 Light다. 공격 범위, 피해량, 도약 시 몸 충돌 처리는 그대로다.
- 실제 피해를 받고 살아남으면 `PlayerHealth.OnSurvivedHit`로 강도를 전달한다. `PlayerMover`의 Heavy Hit Slow Duration(0.25초), Heavy Hit Slow Ratio(0.3)로 걷기·달리기만 조절한다. 스탯 원본을 바꾸지 않는다. 무적은 기존 `PlayerHealth`의 Hit Invincible Time(0.5초)을 쓴다.
- Generic의 Upper와 Dodge 사이에 `Player_Upper` 마스크를 쓰는 Additive Hit 레이어를 넣었다. 첫 프레임 기준, 60fps, 압축·반복 끔. 피격 뒤 Empty로 돌아온다. 하체 Move 상태에만 MoveRate를 곱해 둔화 중에도 상체와 회피의 재생 속도를 유지한다.

### SampleScene 검증

자료는 `D:\AW_Temp\PlayerHitUnity_20261223`에 있다. `AWPlayerHitCheck.cs`와 메타는 검증 후 프로젝트 밖으로 옮겼다. 최종 컴파일 후 콘솔 오류·경고 0건, 씬 저장 변경 없음.

- `final.log` 138개 확인 통과. F8 정식 방에서 기존 전투를 정리한 뒤 가상 키보드·마우스와 테스트 피해로 진행했다. `final.tsv`와 `Player_Hit_Unity.mp4`에서 0초 이동, 4.6초 공격·장전, 9.2초 조준·회피를 정상 속도와 0.25배속으로 비교했다. 게임 카메라는 회전 X 50°, Y 45°다.
- 피해 2의 일반 피격은 걷기 5m/s 유지, 피해 1의 강한 피격은 걷기 5→3.5→5, 달리기 8→5.6→8m/s였다. 하체만 1→0.7→1배, 복귀는 0.25초가 지난 첫 물리 갱신이다. 런타임에서 0.12초·50% 감소로 바꾼 시험도 2.5m/s였다. 정지 후 이동·일시정지·재개를 확인했다. 0.483초 뒤 피해 무시, 0.5초 뒤 다음 반응을 확인했다.
- 이동 중 조준 전환, 권총 사격, 수동 장전 완료, 단검 공격, 구르기 11.43m/s와 대시 20m/s, 사망·재시작을 확인했다. 복제 Animator에서 같은 이동 시점에 상체 5종과 피격 2종을 조합했다. 피격 레이어에 따른 골반·발·코트 본 위치 차이는 0.0001mm 미만, 첫·끝 자세 차이는 0.001mm 미만이었다. 실제 발 미끄러짐과 조작감은 직접 플레이 확인이 남는다.
- 일반 적은 풀에서 소환해 AI로 공격시켰다. 보스 패턴별 검증은 공격 컴포넌트를 직접 실행했다. 사수는 강도를 바꿨다가 되돌려 탄환 재사용도 확인했다. 피해 2인 보스 내려찍기·휩쓸기·충격파는 Light, 돌진·도약 직격은 Heavy였다.
- `BossHitFinal.cs.txt`와 `BossHitFinal.txt`는 별도 F8 보스 AI 재현이다. 1·2페이즈 도약 직격은 각각 Heavy 1회, 옆으로 피해 충격파만 맞으면 Light 1회, 구르기는 0회였다. 착지 높이 변화는 0.001mm 미만이었다. 초기 재시작 검사에서 이전 GameManager를 참조해 GameOver로 끝났고, 현재 인스턴스를 조회하도록 검증 코드를 수정해 다시 확인했다.

## 주인공 피격 모션

2026-12-23 · Blender 제작과 인계까지 진행했다. [v2 원본](Models/Player/Player_Motion_v2.blend)과 Unity의 기존 25클립은 그대로 뒀다.

- [Blender](Models/Player/Player_Hit_v1.blend)를 열고 타임라인을 재생한다. 60fps에서 일반은 20~29, 강한 피격은 76~91프레임이다. [45도 영상](Models/Player/Player_Hit_45_v1.mp4)은 0초 앞, 3.83초 뒤, 7.67초부터 전진 권총·왼쪽 이동 단검이다. 구간마다 정상 속도와 0.25배속으로 확인했다.
- 튜토리얼의 아버지는 충격에도 총을 놓지 않고 시선을 유지한다. 피격 전에 먼저 움츠리지 않는다. 왼쪽 어깨와 가슴이 먼저 밀리고 턱을 당긴 뒤 머리·손목이 늦게 안정된다. 일반은 어깨가 2프레임 뒤 4.2cm, 강한 피격은 4프레임 뒤 8.0cm 뒤로 밀린다. 코트 자락은 기존 이동을 따른다.
- [복싱 영상](https://mixkit.co/free-stock-video/boxers-during-an-amateur-fight-40954/)의 23.98fps 영상에서 44~46프레임에 글러브가 가드에 닿고 48~49에 어깨가 뒤로 밀린 뒤 52 부근부터 가드를 다시 편다. 촬영 배속은 알 수 없어 동작 순서만 참고했다. [철권 8 근거리 타격](https://wavu.wiki/w/images/0/01/T8-p2-steve-df%2B1.mp4)은 60fps에서 91~92 접촉, 94~99 상체 수축, 110~115 복귀다. [권총 타격](https://wavu.wiki/w/images/3/33/T8-p2-victor-2%2C2%2C2.mp4)은 118~119 피격, 122~129 젖힘, 134~143 몸을 다시 접는다. 프레임은 0부터 센다. 발이 밀리거나 오래 멈추는 부분은 제외했다. PlayerMotion 권총 피격 예시는 접속되지 않아 쓰지 않았다.
- 첫 시안은 정지 조준에 맞춰 팔꿈치를 크게 꺾어 발사와 겹치면 오른손 기준 왼손 위치가 최대 29.7mm 달라졌다. 조준·발사·장전 자세에서 양팔 회전을 함께 보정했다. 최종 FBX의 정수·중간 프레임을 기존 조준 121개·발사 16개 자세와 합성했을 때 일반은 각각 최대 0.23·0.65mm, 강한 피격은 0.40·1.23mm 이내다. 장전 40프레임은 17.9→4.4mm, 손을 떼는 구간까지 포함한 장전 전체 최대는 16.1mm다.
- 저장본을 다시 열어 FBX와 전 프레임을 대조했다. 70본 계층·축·단위는 기존 Player.fbx와 같고 로컬 회전 오차는 0.0001° 미만이다. Player_Rig·Root·Hips는 변화가 없다. 달리기 합성에서 발과 코트 본은 기존 이동과 같고 상체는 피격 뒤 기존 자세로 돌아왔다. 달리는 뒷모습에서는 일반 피격이 작게 보인다. 별도 사격·장전 영상과 수치는 `D:\AW_Temp\PlayerHit_20261223`의 `FireReload.mp4`, `metrics.log`, `reopened.log`에 있다.

### Unity 연결 권장안

- [애니메이션 전용 FBX](Models/Player/Player_Hit_v1.fbx)만 별도 에셋으로 가져온다. Generic, 기존 Player와 같은 Bake Axis Conversion, Scale 1을 사용한다. 단일 루트가 생략되지 않도록 [Preserve Hierarchy](https://docs.unity3d.com/6000.0/Documentation/Manual/FBXImporter-Model.html)를 켜고 `Player_Rig/Root/Hips/Spine` 경로가 기존 마스크와 일치하는지 확인한다.
- `Player_Rig|Hit_Light` 0~9(0.15초), `Player_Rig|Hit_Heavy` 0~15(0.25초). Loop Time을 끄고 각 클립의 [Additive Reference Pose](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/ModelImporterClipAnimation-additiveReferencePoseFrame.html)를 0프레임으로 둔다. 첫 자세는 기존 Pistol_Aim 첫 프레임이다. Override로 재생하면 단검과 장전 자세가 권총 조준으로 바뀐다.
- `Upper` 다음, `Dodge` 앞에 `Player_Upper.mask`를 쓰는 Additive 레이어를 둔다. 실제 피해 때 첫 프레임부터 한 번 재생하고 끝에서 빈 상태로 복귀한다. `PlayerHealth.OnDamaged`에는 강도가 없고 사망 이벤트보다 먼저 호출된다. 강도 구분과 둔화 조건은 사용자와 정한 뒤 연결한다. Unity에서 압축 후 짧은 반동, 연속 피격, 조준·장전·단검 공격과 회피·사망 전환을 확인해야 한다.

## 보스 도약 직격 시 수직 튐 수정 · 2026-12-23

- `D:\AW_Temp\BossLanding_20261223`의 `Before.txt`·`Probe.txt`·`Separation.txt`·`After.txt`와 재검증용 `LandingCheck.cs.txt` 참고. SampleScene에서 가상 F8로 정식 방 진입 후 비교 회차는 같은 플레이 세션에서 방을 다시 불렀다. 게임 시간 1/60초, 물리 간격 0.02초. 기존 `MatchedLanding.txt`처럼 Z -15.7m에서 돌진 시작 때 -10.5m로 이동하고 방 시작 4.15초 뒤 보스에게 480 피해를 줬다. 착지 때 플레이어 테스트 무적은 쓰지 않았다.
- 수정 전 정식 방 직격에서 착지 4프레임 전 캡슐이 0.152m 겹쳤다. 분리 방향 Y가 -0.86이고 바닥 광선 누락 없이 0.485m 눌린 뒤 위로 14.35m/s 튀었다. 원본도 0.815m 눌렸다. 앞선 기록의 1.33m와 깊이는 달랐다. 옆이동은 겹침이 없고 구르기는 무적이어도 0.044m 눌렸다.
- 두 캡슐만 무시해도 플레이어의 총 BoxCollider가 남았다. 하강 중 총의 분리 방향 Y도 -0.99였다. 플레이어 레이어 전체와 보스 몸의 접촉을 끄니 눌림이 사라졌다. 단, 착지 때 두 축이 일치한 채 복구하면 1.5m 겹쳐 위로 12m/s 튀었다.
- `TutorialBossAttack`은 공중에서 보스 몸의 `excludeLayers`에 기존 공격 대상 마스크를 더한다. 착지 피해와 충격파 처리 후 두 축이 접촉 여유보다 가까우면 보스 정면으로 그 간격만 확보한다(현재 1cm). 이후 물리가 수평으로 분리한다. 착지·취소·비활성화 때 기존 마스크로 돌린다.
- 수정 후 정식 방 직격은 445프레임 예고 → 502 도약 → 538 피해 2(HP 10→8)와 충격파 시작. 원본·정식 방 직격, Z -10.4m 추가 직격, 1페이즈 직격, D 옆이동, D+Space 구르기 모두 기준 높이 변화 0.002mm 미만, 바닥 광선 누락 0회. 1페이즈는 충격파 없음. 옆이동은 착지 23프레임 뒤 충격파 피해 1회, 구르기는 피해 0회였다.
- 공중 풀 반환 4105프레임에서 마스크 64→0, 4155에 같은 보스 재사용. 공중 처치 4623에 마스크 복구·판정 해제 → 4804 Death 완료까지 전투 유지 → 4816 풀 반환·클리어. Unity 재컴파일 뒤 최종 실행 콘솔 오류·경고 0건.
- 검증 도중 입력 설정 사본 교체 후 복원 오류가 있어 임시 속성만 바꿨다가 복원하도록 검사 코드를 수정했다. 강제 재컴파일로 플레이 중 참조가 끊긴 회차는 제외하고 새 세션에서 위 과정을 완료했다.

## 튜토리얼 보스 돌 틈의 기운과 소멸 · 2026-12-18

- 평면 불꽃은 몸 밖에서 같은 모양이 반복됐다. 첫 입체 버전도 돌 전체가 밝고 흐름이 약했다. 큰 불길은 벌어진 아치에 모으고, [숯불 영상](https://commons.wikimedia.org/wiki/File:Grill_box_fire_240fps.webm)과 [Unity 불꽃 예시](https://realtimevfx.com/t/stylized-fire-with-unity-vfx-graph/17744)를 참고해 틈에 붙은 밑동 위로 끝이 휘고 갈라지게 했다. 사망 즉시 사라지던 현상은 [촛불 소멸 영상](https://commons.wikimedia.org/wiki/File:028_Lighting_and_blowing_of_a_candle_%28normal_speed%29_Video_by_Giles_Laurent.webm)을 참고해 빛이 식은 자리에 연기가 잠시 남도록 고쳤다.
- 보스 프리팹 루트의 `TutorialBossEmbers`가 기존 Enrage·Enhanced·OnDied 신호로 동작한다. Body·Arch는 뼈별 타원, Vents는 틈에서 올라오는 불길이다. Fury 곡선 값은 포효 시작 1.64초 후 1.5까지 올랐다가 2.38초부터 1로 유지된다. Fade Duration은 1.55초다. 비활성 시 그리기와 이벤트 수신을 멈추고, 켜질 때 이전 위치와 사망 상태를 초기화한다.
- `BossRift.shader`는 돌 앞면의 깊이까지만 3D 흐름을 그린다. `M_TutorialBoss_Rift`에서 밝기·속도·소용돌이·연기·깊이 표본 수를 조절한다. 반복 가능한 `RiftFlow.asset`은 64³ RGBA32다. 외부 영상은 참고용이며 게임에 넣지 않았다.
- 포효 중 주먹 아래로 빛이 나오던 범위를 손목으로 좁혔다. 원형 예고가 켜질 때 불길이 공중의 납작한 조각으로 바뀌었다. 개별 자세 미리보기와 F8을 비교해 셰이더의 공용 행렬 참조를 인스턴스별 `TransformWorldToObjectDir`로 교체했다. 같은 휩쓸기 예고를 다시 찍어 돌 틈에 붙어 있는지 확인했다.
- SampleScene에서 가상 F8로 정식 B → 보스방에 진입했다. 테스트 무적과 위치 조정, 런타임 피해를 썼다. 같은 Main Camera 영상에서 1페이즈의 등·팔·몸통·다리 틈, 포효 때 열린 계단 중앙과 양쪽, 6.34초 뒤 다음 내려찍기까지 이어지는 빛을 확인했다. 일부 틈은 자세에 따라 돌과 천에 가린다. 원형·직선 예고와 플레이어는 보인다.
- 첫 입체 버전과 마지막 버전의 밝은 보랏빛 면적을 보조 지표로 비교했다. 같은 화면 범위에서 3프레임 평균이 1페이즈 내려찍기 4,374 → 1,052, 포효 17,803 → 6,907, 2페이즈 내려찍기 9,125 → 3,572픽셀이다. 실행별 자세와 효과 시점은 조금 다르다.
- 영상 9.25초 처치 뒤 불빛이 약해지고 보라 연기가 위로 풀렸다. 사망 1.91초 후 양쪽 첫 단 높이는 3.98/3.92 → 1.93/1.63m였다. 약 3.21초 후 풀 반환·클리어, 같은 개체 재사용 때 1페이즈·분노 0·소멸 0, 비활성 후 효과 중단을 확인했다. 콘솔 오류·경고 0건. 직접 조작과 빌드별 성능은 미검증이다.
- `D:\AW_Temp\BossRift_20261218`에 `Rift-F8.mp4`(1920×1080 중 전투 부분, 24fps), `Rift-Compare.mp4`(처치 시점에 맞춘 공통 영역), `test.txt`, `noise.py`와 검사 기록을 뒀다. 아래 등 중앙 잔불 기록은 교체 전 상태다.

## 튜토리얼 보스 돌 받침과 검보라 잔불 · 2026-12-18

- [받침 편집본](Models/Enemies/튜토리얼보스/ArchSupport/README.md)의 후보와 Unity FBX 해시가 같다. 59,614 → 59,966삼각형, 누락 없이 41본, 컨트롤러 고유 클립 32개다. 기존 FBX 메타·재질·텍스처·컨트롤러와 보스 프리팹의 기존 연결은 유지했다.
- `Chest/BackEmbers`에 URP ParticlesUnlit과 Default-Particle을 쓰는 파티클 하나를 붙였다. 평소 색·크기·수명·초당 방출량은 Particle System에서, 포효 지연·개수·크기·색은 TutorialBossEmbers에서 조절한다. 기존 Enrage 신호에만 반응한다. 사망·비활성 시 예약과 입자를 지운다.
- SampleScene에서 가상 F8로 일반 방 B → 정식 보스방에 진입했다. 테스트 무적, 플레이어 위치 조정과 런타임 피해를 썼다. 게임 카메라에서 양쪽 어깨와 계단이 이어지고 포효 때 중앙 아치가 열린다. 자세에 따라 팔과 계단이 일부 받침과 잔불을 가린다. Blender에서 확인한 사망 초반 겹침은 그대로다.
- 첫 실행에서 686프레임 처치 즉시 잔불 0개. 사망 0.68 → 1.83초 사이 양쪽 첫 단의 월드 높이가 3.86/3.79 → 1.93/1.63m로 내려갔다. 999프레임 Death 완료 뒤 1012프레임에 풀 반환·클리어. 같은 인스턴스를 다시 꺼냈을 때 1페이즈 0개, 정지된 클리어 화면에서 입자만 0.5초 진행해 9개, 비활성 후 0개였다.
- 처음에는 등을 펼 때 보스 루트 기준 입자가 가슴 앞에 남았다. Chest 로컬 공간으로 바꾸고 등 쪽으로 옮겼다. 포효 시작 1.54초 후 32개를 분출한다. 위치만 재검증한 F8에서 1페이즈 12개 → 포효 최대 46개 → 다음 휩쓸기 예고 11개 → 처치 즉시 0개였다. 빨간 바닥 예고가 보이고 분출은 한 번이었다. 두 실행 직후 콘솔 오류·경고 0건.
- 자료는 `D:\AW_Temp\BossEmbers_20261218`의 `check.txt`·`check.png`(첫 실행), `position.txt`·`position.png`(위치 수정 후)다. 일반 조작으로 전투 전체를 검증하지는 않았다.

## 권총 교체 강화탄과 장전 게이지 · 2026-12-18

- 궤적 색 추가 후 SampleScene C에서 가상 클릭과 Q로 일반탄과 교체탄을 쐈다. 마지막 클릭이 전달되지 않아 재사용 일반탄은 WeaponSystem.TryAttack으로 발사했다. 같은 탄이 풀에서 재사용되며 노랑·주황 → 청록·파랑 → 노랑·주황으로 바뀌었다. 궤적 수명은 모두 0.12초였다. `D:\AW_Temp\Trail_20261218_0041`의 shots.txt와 1.png·2.png 참고.

- 기존 BackstepShot 스킬과 SO의 GUID를 유지해 QuickDraw로 교체했다. PistolData와 단검은 그대로다. 일반 사격과 같은 조준·피해·치명타·관통 계산을 쓰고 교체탄은 항상 1발이다. 공격을 누른 채 교체해도 일반탄이 겹치지 않게 교체탄부터 발사 대기를 시작한다. 연사 효과는 발사 시점의 강화 적용 간격에만 반영한다.
- SampleScene 정식 방 C, 1920×1080에서 방 진행과 적을 멈추고 Input System 가상 키보드·마우스로 검사했다. 사용자 설정은 피해 7, 탄창 6, 간격 0.5초, 장전 2초였다. 단검에서 커서를 바꾸며 Q와 사격을 동시에 입력했다. 몸과 탄 방향 차이 131.35°, 커서 투영 오차 0.0027px, 이동 0m, 탄창 6/6, 한 발 피해 10(7×1.5를 기존 Mathf.RoundToInt로 정수화). 교체 쿨타임 5초와 연속 Q 차단, 단검 교체·일반 공격 1.6m·100°를 확인했다.
- 설정 간격 0.41667초, 교체탄 이후 실제 간격 0.418~0.428초. 2.007초에 기본 간격으로 돌아왔고 복귀 후 발사 간격은 0.502초였다. 런타임 강화로 피해 10, 3발, 관통, 탄창 8, 간격 0.4초를 적용했을 때 교체탄은 피해 15 한 발, 탄창 8/8, 간격 0.33333초였다. 일반탄은 피해 10씩 3발로 탄창 1발을 썼다.
- 장전 시간은 시작 시 고정해 게이지와 완료 판정을 맞췄다. 수동 2.007초, 자동 2.010초. 머리 위 44px 원형 게이지는 이동 중 투영 오차 0px, 중간 진행률 48.8%·47.7%였다. 완료·단검 교체·즉시 충전·무기 비활성·사망 시 메시 정점 0개였다. 사망 시 강화된 기본 간격 0.4초, 재시작 후 0.5초와 6/6을 확인했다.
- 첫 검사 종료 때 Input System의 ApplySettings에서 어설션이 발생했다. 임시 입력 설정 교체를 제거하고 기본 입력 설정으로 정식 방 B에서 반복했다. 몸과 발사 방향 155.29°, 오차 0.0029px, 효과 종료 2.001초, 단검 전진 3m, 런타임 장전 시간 0초에서 시작 이벤트 0회와 게이지 정점 0개를 확인했다. 종료 후 Unity 콘솔 오류·경고 0건. 실제 이동 적과 싸울 때 조작감은 미검증이다.
- `D:\AW_Temp\Pistol_20261218_0003`의 run.txt·repeat.txt·editor.txt와 Game.png 참고. 탄 오차는 발사 직후 해당 탄의 초기 속도로 측정했다. 이후 다발 검사에 함께 잡힌 이전 교체탄은 제외했다.

## 커서와 원거리 탄 방향 일치 · 2026-12-17

- 바닥 Y=0을 보고 보간 중인 몸과 옆으로 0.348m 벗어난 총구의 정면이 그대로 탄 방향이었다. 교체 첫발은 입력 갱신 전에도 발사된다. `RangedWeapon`은 초기화 때 소유자의 `IRangedAim`을 받아 매 발 분산 전에 한 번 호출한다. `PlayerRotator`는 그 시점 입력·카메라 광선과 실제 총구를 쓴다. 몸 회전과 단검 판정은 유지했다.
- 카메라 광선이 처음 맞힌 Enemy 표면을 총구에서도 볼 수 있어야 한다. 트리거는 제외하고 가림 레이어는 기본 Default·Destructible이다. 나머지는 총구 높이 평면을 쓴다. 총구·플레이어 수평 거리 0.5m 이내, 안쪽 역방향, 투영 실패, 조준 제공자 없음은 총구 정면으로 발사한다.
- 관통 강화 시 기둥 뒤 적도 7 피해를 받았다(`pierceBefore.txt`). 기존 충돌에서 관통탄은 무조건 계속 이동했다. 이제 피해를 받지 않는 일반 충돌체에 닿으면 풀로 돌려보낸다. 적 두 명을 관통해 각각 7 피해를 주고 기둥 뒤 피해는 0이었다. 기둥에 총구가 들어가면 총구에서 시작한 가림 검사가 실패해 적 표면부터 역으로 검사했다. 같은 위치에서 수평 발사와 피해 0을 확인했다.
- Unity SampleScene 1920×1080, 오프셋 (0, 10, -8.6), 정식 방 B(전)·A(후). 방 진행과 AI를 멈추고 같은 위치에서 근접 적 프리팹과 가상 마우스·키보드로 검사했다. 클릭과 동시에 커서를 바꿨다. 월드 +X 2m, -X 5m, +Z 4m, -Z 3m 첫발 명중 1/4 → 4/4. 실제 초기 속도로 목표 거리까지 뻗은 점의 화면 오차가 각각 250.8·482.2·20.9·478.1px에서 모두 0.005px 미만으로 줄었다. 입력 처리 프레임에 총구에서 생성되고 0.119~0.259초 뒤 피해가 들어갔다.
- 빈 공간·적 옆 빗나감은 수평, 카메라·총구 가림과 벽은 뒤쪽 피해 0, 트리거 무시, 근접·투영 실패·조준 제공자 없음은 정면과 0° 차이였다. 런타임 3발 20° 분산의 중앙과 양 끝 각도 차이 각 10°, R 장전 약 1.01초, Q 교체 2발 간격 약 0.117초·각 발 오차 0.005px 미만·탄창 6 유지, 단검 교체와 일반 공격 1.6m·100° 확인. 최종 콘솔 오류·경고 0건.
- `D:\AW_Temp\Aim_20261217_154350`의 `before.txt`, `after.txt`, `extraFinal.txt`, `console.json` 참고. 전 로그는 이전 탄도 함께 기록돼 `spawnErr=0.0000`인 탄을 비교했다. 추가 검사 초기 두 번은 가상 마우스가 (0, 0)으로 읽혀 제외했다. 플레이 프레임 안에서 입력 좌표 일치를 확인하고 다시 측정했다. 이동 표적과 수동 조작감은 미검증이다.

## 망각의 심연 정식 튜토리얼 배치 · 2026-12-17

- `Dungeon_Tutorial`의 일반 방 참조 3개와 최종 방 참조 1개만 바꿨다. 일반 방 4개를 고르는 방식, 전투 데이터와 보상, 보스 로직은 유지했다. 기존 방 4종, `Room_OblivionV2`, 씬, Blender 원본은 수정하지 않았다.
- `Room_Oblivion_A`는 좌우 기둥 사이로 빛이 드는 통로를 냈다. B는 중앙 기둥과 석함을 두르고 가운데 석문을 키웠다. C는 석함 두 줄 사이에 가로 빛을 뒀다. Final은 외곽에 깃발과 기울어진 아치를 두고 중앙의 두 원을 옅게 새겼다. 보스방의 막힌 문 뒤 계단은 열린 출구로 오인할 수 있어 뺐다.
- [공식 보상 미리보기 설명](https://www.supergiantgames.com/blog/hades-welcome-to-hell-update-patch-notes/)은 문 표시의 일관성만 참고했다. 두 보상 SO의 아이콘이 비어 있어 기존 Image를 마름모로 돌리고 색과 한글 이름을 석문 안에 배치했다. 보스 진입 문은 기존 동작대로 글자만 표시한다. 외부 에셋은 쓰지 않았다.
- 공통 `Island`는 40×40m 바닥과 폭 4m에 맞춘 다리, 절벽과 안개를 묶는다. `Passage`는 원본 출구 중심 Z 20m에 배율 0.56으로 붙였다. `Pier`는 기존 1.5×3×1.5m 판정 아래에 시각 모델을 연결한다. 석함은 기존 `StoneCoffer` 10개씩이다. 방마다 자식 충돌체로 NavMesh를 굽는다.
- F7 판석의 검은 고정 그림자는 그대로 옮길 수 없었다. 기존 Court 중앙 판석을 4m 단위로 골라 큰 명암을 줄인 뒤 각 방의 빛과 기둥 밑 그늘을 4096² JPG에 구웠다. 기둥·캐릭터·석함 그림자는 실시간이다. 고정 기둥이나 문을 옮기면 해당 방의 바닥도 다시 굽는다. 기둥 최종 선정은 보류했다.
- 기존 난간 끝의 직각 돌이 통로를 침범해 원본 메시에서 직선 구간만 `ParapetRun.asset`으로 분리했다. 짧은 구간은 같은 파일의 `ParapetSpan`을 쓴다. 카메라에 걸린 서쪽 원경은 바깥과 아래로 옮겼다. 대형 기둥 받침도 벽 밖으로 밀었다. `Sightlines.txt`에서 높이 8cm를 넘는 외곽 장식 정점의 전투 구역 침범은 0개다. 0.5m 간격으로 장애물 자리를 빼고 정지 카메라에서 몸통·머리 시선 45,506개를 검사했다. 시선을 막은 174건 모두 기존 RoomOcclusion의 완화 범위 안이었다. 이동 중 모든 프레임을 보장하는 검사는 아니다.
- `Compare.txt`에서 원본 충돌체 120개와 적용본의 위치·방향·크기·레이어·트리거를 대조했다. 소환점 32곳과 RoomData, 플레이어 시작점, 소환 예고, 출구 수가 일치했다. 최종 방의 기존 출구 하나는 사용하지 않는다.
- Unity 6000.7.0f1 SampleScene 플레이 모드에서 가상 키보드, 강화 선택 버튼 호출, 테스트 무적과 런타임 피해를 사용했다. 초기에 게임 뷰가 포커스를 잃자 가상 키보드가 꺼져 3번째 방에서 멈췄다. 테스트 동안 백그라운드 입력을 유지하고 가상 장치 상태를 확인해 다시 실행했다. 석함 파괴 뒤에는 경로가 갱신될 시간을 두고 재검사했다.
- `Pass.txt`는 C → A → C → B → 보스, `FinalRoute.txt`는 A → C → A → C → 보스다. 두 번 모두 테스트 키·방 강제 교체·플레이어 위치 지정 없이 일반 4방과 보스를 클리어했다. 각 방의 소환점 8곳에서 중앙까지 경로가 연결됐다. 전투 중 출구는 닫히고 클리어 뒤 열렸다. 석함 자리 경로 복원, E 회복과 강화 3택, 문별 다음 방 보상, 이전 방 비활성화, 새 방 1개를 확인했다. 활성 NavMeshAgent 이탈은 각각 0/4,199회와 0/4,297회였다.
- `FinalRoute.txt`에서 돌진 → 체력 320 → 포효 → 도약·충격파 → 4498프레임 처치와 판정 해제 → 4682 Death 완료 → 4691 비활성·풀 반환과 클리어, 시간 정지를 확인했다. 사망 처리 코드는 그대로다. `Shortcuts.txt`에서 C 구르기 4.11m, 단검 교체 후 대시 5.33m, F7 샘플 다리 진입, F8 보스방 로드를 확인했다.
- 보스 도약 직격 검사는 별도로 했다. `Pass.txt`에서 플레이어 높이가 4프레임 낮아져 `FinalRoute.txt`에 바닥 광선과 속도를 추가했다. 도약 착지와 동시에 바닥이 감지되는데도 플레이어가 최대 0.51m 눌린 뒤 튀었다. 공용 바닥과 두께를 1m로 맞추고, 보스 높이를 원본과 맞추기 위해 F7의 0.1m 복셀 재정의를 끄고 원래 NavMesh 기본값을 썼다.
- `MatchedLanding.txt`에서 원본과 적용본을 번갈아 불러와 게임 시간 간격을 1/60초로 고정하고 돌진 시작 때 플레이어를 같은 두 좌표로 옮겼다. Z -10.5m에서 둘 다 도약 직격 때 기준 높이보다 1.33m 내려갔고 이후 Y 2.5m로 복귀했다. Z -10.4m에서 원본은 최고 8.22m 튀었고 적용본은 최대 1.33m 눌렸다. 네 번 모두 바닥 광선 누락은 없었다. 보스 캡슐이 이동하며 플레이어를 누르는 것으로 추정한다. 보스·플레이어 판정은 바꾸지 않았다. 도약 중 두 캡슐의 접촉점과 분리 속도를 별도로 비교한다.
- 최종 `Clear.txt`는 B → A → B → A → 보스다. 4341프레임 구르기 시작 → 4352 도약 착지·충격파 → 4363 회피 이동 종료(3.89m) → 4429 처치 → 4613 Death 완료 → 4622 풀 반환·클리어와 정지. 플레이어 기준 높이보다 1cm 넘게 낮아진 표본 0/4,620회, 활성 에이전트 이탈 0/4,390회다. 테스트 무적으로 피해 무효 시간이나 난이도를 평가하지 않았다.
- 출구는 방을 지정한 별도 시험에서 주인공을 각 문 앞으로 옮기고 전진 키를 입력했다. `AllDoors.txt`에서 7개 문 모두 잠금 상태에서 Z 19m에 멈췄고 개방 후 계단을 밟아 다음 방으로 진입했다. 트리거는 Z 20.68m 부근에서 동작했다. 개방과 같은 프레임의 길 찾기 결과를 쓰지 않고 `DoorsAfterCarve.txt`에서 0.58초 뒤에 재검사했다. 개방 후 모든 문까지 경로가 이어졌고 계단 통과 중 바닥 누락 0/268회, 이전 방 제거와 다음 보상 일치 7/7회였다.
- 자료는 `D:\AW_Temp\TutorialRooms_20261217`에 있다. `Overview.png`는 별도 45도 전경이며, `Combat.png`와 `Gates.png`는 실제 1920×1080 게임 카메라(회전 50°·45°, 오프셋 0·10·-8.6) 캡처를 묶었다. 왼쪽 위부터 A·B·C·보스 순이다. `Screens.txt` 참조. 재임포트한 네 바닥의 의존성 해시가 유지됐고 Unity 재컴파일과 최종 플레이 후 콘솔 오류는 없었다.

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

### 근접 모션 v2 · 2026-12-17

[Blender 소스](Models/Enemies/망각자/Enemy_Melee_Motion_v2.blend)의 `AW_Melee_Motion` 씬에서 `AW_Melee_Preview`를 재생한다. 60fps, 1~527프레임이며 대기 → 추격(145) → 공격(253, 타격 289) → 피격(337) → 재추격(371) → 사망(443) 순이다. 전환은 Blender 예시다. Unity는 같은 5종을 기존 컨트롤러와 상태 머신으로 전환한다.

| 클립 | Blender / Unity 프레임 | 길이 | 반복 | 동작 |
| --- | --- | --- | --- | --- |
| Idle | 1~145 / 0~144 | 2.4초 | 예 | 구부정한 몸을 한쪽에 기대고 숨을 고른다. 가면이 몸보다 먼저 돌아가고 양 주먹은 서로 다른 시점에 멎는다. |
| Chase | 1~37 / 0~36 | 0.6초 | 예 | 3.5m/s에서 한 주기 2.1m. 뒤꿈치에서 발끝으로 지지점을 옮기고 골반과 반대로 어깨가 돌며 무거운 팔이 뒤따른다. |
| Strike | 1~85 / 0~84 | 1.4초 | 아니요 | 골반을 뒤로 싣고(23) 가슴을 비틀어 왼주먹을 든다(29). 37에서 가장 멀리 뻗고 42에 몸이 가장 낮아진 뒤 반동을 흡수한다. |
| Hit | 1~27 / 0~26 | 약 0.433초 | 아니요 | 가슴이 먼저 밀리고 가면과 팔, 천이 따라온다. 무릎으로 충격을 흡수한 뒤 몸을 한 번 앞으로 접고 돌아온다. |
| Death | 1~85 / 0~84 | 1.4초 | 아니요 | 오른주먹(30), 오른무릎(31), 왼무릎(36), 왼주먹(39) 순서로 바닥을 받친다. 고개와 옷자락이 뒤늦게 가라앉는다. |

- 인계 폴더는 `D:\AW_Temp\MeleeV2_20261217`이다. 독립 파일은 `fbx\Enemy_Melee.fbx`, 같은 45도 카메라로 촬영한 좌측 v1·우측 v2 비교 영상은 `Enemy_Melee_Compare_v2.mp4`, 단독 영상은 `Enemy_Melee_Preview_v2.mp4`다. 소스와 FBX는 각각 검증한 `trial7.blend`, `fbx_check\Enemy_Melee.fbx`와 동일하다.
- 기존 FBX의 GUID와 .meta, M_Enemy_Melee, Generic·Bake Axis Conversion, 컨트롤러와 프리팹을 유지한다. 테이크 이름은 `AW_Melee_Rig|AW_Melee_<클립>`이며 Preview·QA·리프 본은 내보내지 않았다. 기본색과 노멀은 FBX에도 내장했다. Root 이동은 없고 이동 주체는 NavMeshAgent다. 가면과 의상, 돌주먹, 원본 메시 14,846정점·29,852삼각형, 31본(천 9개), 정점당 최대 4본을 유지했다.
- Enemy_Melee 데이터와 프리팹, EnemyController·MeleeEnemyAttack·EnemyAnimator 기준으로 예고 0.6초 뒤 정면 OverlapBox 1회(길이 2m, 폭 1.6m), 회복 0.8초다. 타격은 Blender 37 / Unity 36에서 왼주먹 앞끝이 전방 1.942m에 이른다. AttackSpeed와 기존 코드 판정을 유지한다. 사망 즉시 충돌체·에이전트를 끄고 OnDied를 보낸 뒤 1.6초에 풀로 돌아가므로 마지막 자세가 약 0.2초 남는다. Unity에서 연속 공격, 이동 중 피격, 사망·풀 재사용을 확인할 것.
- 첫 시안의 사망 시 옷자락이 최대 25.3cm 바닥 아래로 내려갔다. 손·무릎만 맞춘 상태에서 앞뒤 천과 띠의 스킨 최저점을 기준으로 두 마디씩 접도록 바꿨다. 팔에 걸리던 어깨 천도 들어 올리는 시점을 조정했다. 45도 영상과 527프레임 메시 재검사에서 바닥 아래 정점은 없고, Head 100% 고정 정점 313개(가면 포함)의 강체 대비 오차는 0.001mm 미만이었다. 천과 몸의 분리된 면을 대상으로 한 교차 검사에서 추격은 0, 공격 최대 5쌍, 사망 최대 2쌍이 왼쪽 빗장뼈 부근에 남았다. Unity 적용 후 결과는 아래에 기록했다.
- 연속 두 프레임 모두 높이 12mm 이내인 발바닥 정점에 3.5m/s 전진을 적용해 수평 변위의 중앙값을 구했다. 이 값의 최댓값은 왼발 17.65→0.49mm, 오른발 6.29→1.55mm다. 추격 중 본의 최대 프레임 회전량은 33.62→14.12도다. 검증 폴더의 `logs` 아래 `fbx_validation.json`, `trial7_motion_metrics.json`, `trial7_all_contact.json`, `trial7_other_all.json`, `video_final.log`와 `play_*.json`을 참고한다.

#### Unity 적용과 SampleScene 검증 · 2026-12-17

- [FBX](../Assets/Art/Models/Enemies/망각자/Enemy_Melee.fbx)만 교체했다. 교체 전 FBX는 커밋 `0311659`에 있고 [Blender v1](Models/Enemies/망각자/Enemy_Melee_Motion_v1.blend)도 보존했다. GUID `7b25a3e6063b5894c8329ad8b91b4ded`, .meta, 클립 ID·길이·반복 설정, Generic 31본, 재질과 스케일 1을 유지했다. Idle 높이 약 1.96m. 임포트한 Strike의 최대 전방 도달은 36/60초에 1.942m, 총 1.4초다. 프리팹의 0.6/1.4초와 일치해 설정과 판정 코드를 유지했다.
- SampleScene에서 풀로 망각자 한 마리를 추가해 자동 관찰했다. 기존 웨이브는 뒤에 합류했다. Idle → Chase(최대 3.50m/s) 중 런타임 피해 1로 Hit → Chase를 확인했다. 첫 캡처 직후 긴 프레임으로 첫 피해까지 0.741초가 걸려 캡처 없이 재측정했다. 예고 표시 후 0.6140초와 0.6144초에 실제 공격으로 플레이어 HP가 10 → 9 → 8로 줄었다. 첫 회복 0.814초 뒤 재추격했다.
- 런타임 치명 피해 직후 충돌체와 에이전트가 꺼졌다. Death 재생률 112%까지 활성 상태였고 사망 1.618초 후 풀에 반환됐다. 같은 개체가 HP 30, Idle, 충돌체·에이전트 활성, 예고 꺼짐으로 재사용됐다.
- 쿼터뷰(기울기 50°, 방위 45°) 추격·예고 화면 두 장과 재생 중 메시 표본 358개에서 큰 접지 이상은 보이지 않았다. 모델 발 기준면 대비 메시 최저점은 −2.17cm다. 추격 중 기준면 12mm 이내에 연속으로 머문 정점의 프레임별 수평 이동 중앙값은 60Hz 환산 최대 12.24mm였다. 화면에서 큰 천 관통은 보이지 않았다. 직접 조작과 모든 각도의 천 교차는 확인하지 않았다. 왼쪽 어깨 안쪽의 작은 겹침은 튜토리얼 테스트 범위에서 허용한다.
- Unity 재컴파일 완료, 콘솔 오류 0건. 플레이 전환 중 MCP WebSocket 경고 1건이 있었고 이후 명령과 로그 확인은 정상이다. 검증 폴더 `D:\AW_Temp\MeleeV2_20261217\UnityPlay`에 `import.txt`, `samples.txt`, `play.txt`, `timing.txt`, `Chase.png`, `Strike.png`를 뒀다.

#### 직접 재생한 동작 참고 자료

프레임 번호는 1부터 센다. 공개 영상은 로컬에서 정상 속도와 느린 속도로 재생해 연속 프레임을 대조했다. 원본 주소·해시는 검증 폴더의 `ref\refs.tsv`에 있다. Blender Studio의 Weight Shift와 Walking은 영상 재생을 확인하지 못해 아래 관찰에 포함하지 않았다.

- [에든버러대 WeightGait 보행 표본](https://datashare.ed.ac.uk/bitstreams/063852eb-e042-4d55-83d9-fb667d95b327/download)에서 7fps 기준 1프레임에 앞발이 지지하고 뒤쪽 발끝이 남는다. 2~3에 다리가 지나고 4~5(0.43~0.57초)에 뒤꿈치로 받으며 6에 뒤쪽 발끝을 뗀다. 이 순서를 더 빠른 추격 보폭에 맞췄다.
- [StrengthLog Ball Slams](https://www.strengthlog.com/ball-slams/)의 10fps 시범에서 9~11(0.8~1.0초)에 팔을 높이 들고 13~15에 골반·무릎·가슴이 먼저 내려온다. 16~17에 공이 닿고 18~21에 낮게 받아낸다. 준비와 회복의 무게 이동에 반영했다.
- [Riot의 말파이트](https://www.leagueoflegends.com/en-us/champions/malphite/) 공식 30fps 영상 중 [E](https://lol.dyn.riotcdn.net/x/videos/champion-abilities/0054/ability_0054_E1.mp4)는 16~18에 들고 19~21에 낮아진 뒤 22(0.70초)에 원형 효과가 나타난다. 24~27의 반동과 32~36의 복귀가 구분된다. [W](https://lol.dyn.riotcdn.net/x/videos/champion-abilities/0054/ability_0054_W1.mp4)는 132~136에 팔을 벌려 준비하고 137~138(4.53~4.57초)에 빠르게 내린 뒤 142~146에 돌아온다. 큰 돌주먹이 쿼터뷰에서 읽히는 시점과 가속을 참고했다. 실제 피해 시점은 AbyssWalker 코드에 맞췄다.

### 기존 v1 제작과 Unity 적용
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
