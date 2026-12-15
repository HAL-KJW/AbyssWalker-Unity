# 튜토리얼 보스 모션 v1

[쿼터뷰 영상](Enemy_TutorialBoss_Preview.mp4)에서 공격별 예고와 착지를 확인한다. [모션 파일](Enemy_TutorialBoss_Motion_v1.blend)을 열고 스페이스바를 누르면 Preview_TutorialBoss가 재생된다. Blender 타임라인의 마커로 각 동작을 찾을 수 있다. [리그 파일](Enemy_TutorialBoss_Rig_v1.blend)에는 키가 없다.

## 연출과 구조

망각의 심연에 떠 있는 끊긴 계단을 억눌린 분노의 신호로 썼다. 평소에는 양쪽이 하나의 아치처럼 맞물린다. 내려찍기에서는 들어 올리는 팔 쪽이 먼저 열리고, 세 번째 강타에서는 두 계단이 함께 솟는다. 충격파 때는 양옆으로 벌어진다. 충돌 후에는 계단이 어깨로 돌아오지만 사망하면 각각 떨어져 멈춘다. 포효는 연출용이며 전투에 새 대기 시간을 추가하지 않는다.

- Blender 5.3.1, 60fps, 임시 높이 약 3.82m. AW_TutorialBoss_Rig와 Boss_Skin, 루트 포함 35본, 정점당 최대 4본. 텍스처 3장 내장.
- 원본에서 붙어 있던 등 계단을 어깨와 중앙 균열에서 나누고 절단면을 막았다. 두 조각은 같은 스킨 안에서 Stair.L과 Stair.R에 각각 고정했다. 사망 때 위치 키도 필요하다.
- 가면과 주먹 중심은 단단하게 고정했다. 어깨와 팔꿈치 주변은 가중치를 나누고, 늘어진 천은 Mantle, Tassel, Stream, Loin, Skirt 계열로 제어한다.
- 영상은 30fps로 출력했다. 왼쪽 프레임 수는 원본 60fps에서 경과한 간격이다. 바닥 이동, 주황색 범위, 푸른 고리는 확인용이다. 실제 플레이어 추적과 벽 충돌은 영상에서 시뮬레이션하지 않는다.

## 재생 순서

| 시작 프레임 | 동작 | 클립 순서 |
| --- | --- | --- |
| 1 | 대기·포효·추격·피격 | Idle → Roar → Chase → Hit |
| 306 | 1페이즈 내려찍기 | Slam_R → Slam_R_Impact → Slam_L → Slam_L_Impact → Slam_Recover |
| 494 | 휩쓸기 | Sweep_Windup → Sweep → Sweep_Recover |
| 630 | 돌진 | Charge_Windup → Charge 반복 → Charge_Brake → Charge_Recover |
| 814 | 도약 | Leap_Windup → Leap → Land → Land_Recover |
| 986 | 2페이즈 내려찍기 | 2타의 Slam_L_Impact 뒤에 Crush → Crush_Impact → Crush_Recover |
| 1226 | 역회전 | Sweep 뒤에 Sweep_Reaim → Sweep_Reverse → Reverse_Recover |
| 1414 | 연속 돌진·충돌 | Charge_Brake → Charge_Reaim → Charge 반복 → Crash → GetUp |
| 1779 | 도약·충격파 | Leap_Windup → Leap → Shockwave → Land_Recover |
| 1996 | 피격·사망 | Hit → Death |

## 추후 Unity 연동 메모

현재 Blender까지만 제작했다. Generic으로 내보낼 때 확인용 Preview_TutorialBoss를 제외하고 나머지 31개만 사용한다. 루트 모션은 끄고, 뼈 위치와 회전을 함께 굽는다. Idle, Chase, Charge만 반복한다.

- Enemy_TutorialBoss와 TutorialBossAttack의 현재 설정 기준이다. 첫 예고는 57간격(0.95초), 재조준은 39간격(0.65초), 후딜은 66간격(1.1초)이다. 연타 사이의 방향 변경은 AI가 맡는다.
- 내려찍기는 준비 클립 마지막에 접지하며 Impact 첫 프레임에서 판정한다. 휩쓸기는 Sweep 또는 Sweep_Reverse 시작에 원형 판정이 한 번 발생한다. Impact, Sweep, Charge_Brake, Land는 13간격이므로 0.22초에 맞춰 재생한다.
- 추격은 4m/s 기준이다. 돌진은 19m/s로 최대 15m를 이동하며 Charge를 반복한다. 벽이 막으면 어느 타에서든 즉시 Crash로 짧게 섞어 전환하고 2초 뒤 GetUp으로 회복한다. 끝까지 달리면 Charge_Brake로 전환한다.
- Leap은 36간격(0.6초)이다. 높이 4m의 포물선은 연결 미리보기에만 넣었다. 착지 즉시 일반형은 Land, 강화형은 Shockwave로 전환한다. 고리 반경 1.32→9m, 속도 8m/s 기준 약 0.96초에 맞춰 58간격으로 만들었다.
- 보스 공격 코드의 임시 body 회전이 새 모델의 휩쓸기·쓰러짐에 중복되지 않게 분리해야 한다. 다음 작업에서 패턴·단계·타수 전환을 Animator에 연결하고, 충돌 조기 전환과 Death 종료 후 풀 반환을 확인한다. 실제 판정 길이까지 전달되는 지면 효과와 음향은 포함하지 않았다.
