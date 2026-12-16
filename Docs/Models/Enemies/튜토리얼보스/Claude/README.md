# 튜토리얼 보스 · Claude 버전 (리그·모션 v1)

Codex 버전과 비교하기 위해 Tripo 원본(`../Enemy_TutorialBoss_Tripo_v1.glb.glb`)에서 리깅부터 따로 만들었다. Codex 파일과 애니메이션은 열거나 참고하지 않았다. 이 버전을 Unity에 적용했다(`Assets/Art/Models/Enemies/튜토리얼보스/`, 재내보내기는 `Scripts/export_unity.py`).

| 파일 | 내용 |
|---|---|
| [Enemy_TutorialBoss_Claude_Rig_v1.blend](Enemy_TutorialBoss_Claude_Rig_v1.blend) | 작업용 리그. 가중치, IK 조작부(손·발 목표, 무릎·팔꿈치 극), 클립별 조작 키(`클립명_Ctrl` 액션 31개) |
| [Enemy_TutorialBoss_Claude_Motion_v1.blend](Enemy_TutorialBoss_Claude_Motion_v1.blend) | 내보내기용 FK 리그 + 31클립 + 연결 미리보기(Preview 컬렉션·Quarter45 카메라) |
| [Enemy_TutorialBoss_Claude_Preview.mp4](Enemy_TutorialBoss_Claude_Preview.mp4) | 전체 동작 연결 쿼터뷰 영상 (854×480, 20fps, 약 41초) |
| [Scripts/](Scripts) | `export_unity.py`: Motion 파일에서 Unity용 FBX(60fps, 미리보기 제외)와 텍스처(RM→Mask) 내보내기. 재생성 스크립트(작업 폴더 `D:/AW_ClaudeBoss` 기준). 순서: ana → build_rig → anim_a(조작 키·IK 굽기·접지 보정) → post(떨림·관성·사망 계단·미리보기) → prep_render → render_seq. 자세 수정은 `poses.py` |

## 연출 방향: 억눌린 분노와 등 계단

**부위별 재질과 움직임 (v1.1)**
- 돌(몸통·팔다리·주먹·견갑·등 계단): 출렁이거나 잘게 떨지 않는다. 작은 돌 조각은 한 뼈에 고정해 형태를 유지하고, 계단은 관성 없이 몸에 단단히 붙어 의도한 동작으로만 움직인다. 떨림은 힘주며 버티는 느리고 작은 흔들림만 남겼다.
- 천(푸른 띠·허리천·등천·가슴천·팔 끝 천): 스프링 사슬로 늦게 따라오고 멈춘 뒤 가라앉는다.
- 가면(흰 판): 가슴에 단단히 고정되어 몸 기울기를 상쇄하며 시선만 움직인다.
- 등 계단은 원본보다 넓고 높은 아치로 키웠다(가로 1.4배, 높이 1.7배, 어깨 받침 기준). 전체 높이 약 3.8m.

- 계단은 보스가 짊어진 짐이다. 1페이즈에는 계단 아치가 닫힌 채 몸을 짓누르고, 보스는 어깨를 웅크린 채 떨며 참는다. 모든 준비 동작에 "참다가 터지는" 떨림 구간을 넣었다.
- 계단은 좌우 두 갈래(L1·L2, R1·R2)를 각각 아래·위 조각으로 나눈 4개 뼈다. 아래 조각은 어깨 받침, 위 조각은 꼭대기에서 맞물리는 아치다.
- 2페이즈 전환(Enrage)에서 아치가 갈라지며 포효한다. 이후 계단은 벌어진 채 떨린다. 3타 강타는 벌어진 아치가 크게 열렸다 타격 순간 닫히며 두 번째 '쿵'을 만든다. 2페이즈 도약은 착지 순간 아치가 터지듯 벌어지며 충격파와 맞물린다.
- 사망 시 비명을 지르는 동안 무거운 계단이 위 조각부터 등을 타고 스르륵 미끄러져 바로 밑 발치에 내려앉는다. 비명이 끊기면 쓰러지지 않고, 주먹을 짚은 기본 자세에서 힘이 빠진 채 고개를 떨군 자세로 멈춘다.
- 가면은 몸통 기울기를 상쇄해 플레이어를 계속 노려보고, 포효·비명 때만 하늘로 젖힌다.

## 클립 (60fps 제자리 동작)

코드 타이밍: 예고 `windupTime 0.95s = 57f`, 연타 재예고 `comboWarning 0.65s = 39f`, 판정 `impactTime 0.22s = 13f`, 회복 `recoverTime 1.1s = 66f`, 도약 `leapTime 0.6s = 36f`, 충격파 1→9m ÷ 8m/s = `60f`, 기절 `stunTime 2s = 120f`.
준비 클립 마지막 프레임이 판정(Execute) 순간이고, Strike/Spin/Land 클립의 0프레임이 타격이다.

| 클립 | 길이 | 단계 | 내용 |
|---|---|---|---|
| Idle / Idle_P2 | 240 | 루프 | 4초에 2번 쉬는 느리고 무거운 숨, 한 번 주먹을 쥠 / 2페이즈: 계단 벌어짐, 4초에 3번 거친 숨 |
| Run | 48 | 루프 | 주먹을 짚는 무거운 질주, 4m/s 기준 |
| Slam_Windup → Slam_Strike | 57 → 13 | 예고 → 판정 | 양주먹을 머리 위로 들고 떨다 내려찍기 |
| Slam_ReWindup → Slam_Strike | 39 → 13 | 재예고 → 판정 | 2연타째 (2페이즈 2타째도 동일) |
| Slam_HeavyWindup → Slam_HeavyStrike | 39 → 13 | 2페이즈 3타 | 계단 아치를 크게 열고 오른발 내딛어 강타 |
| Slam_Recover / Slam_HeavyRecover | 66 | 회복 | 주먹을 끌어 올림 / 발을 거두고 2페이즈 자세로 |
| Sweep_Windup → Sweep_Spin → Sweep_Recover | 57 → 13 → 66 | 휩쓸기 | 상체를 감아 버티다 0.22초 1회전(위에서 시계 방향), 관성으로 더 돌다 버팀 |
| Sweep_ReverseWindup → Sweep_ReverseSpin → Sweep_ReverseRecover | 39 → 13 → 66 | 2페이즈 | 반대로 다시 감아 역회전 |
| Charge_Windup → Charge_Run | 57 → 24 루프 | 돌진 | 계단을 숙여 성벽을 박듯 버티다 질주(19m/s) |
| Charge_Stop → Charge_Recover | 13 → 66 | 정상 종료 | 급정지 관성으로 상체·계단이 앞으로 쏠림, 머리를 털며 일어섬 |
| Charge_ReWindup | 39 | 2페이즈 | 방향을 다시 잡아 재돌진 |
| Charge_Crash → Charge_GetUp | 120 → 66 | 벽 막힘 | 엎어져 2초간 분에 차 바닥을 내리침 → 팔로 밀어 일어섬 |
| Leap_Windup → Leap_Air | 57 → 36 | 도약 | 짓눌린 듯 웅크려 모음 → 공중에서 주먹을 들었다 착지와 함께 내려침 |
| Leap_Land / Leap_LandShock → Leap_Recover | 13 / 60 → 66 | 착지 | 1페이즈 짓눌림 / 2페이즈 계단 아치 폭발·포효 |
| Hit | 24 | 피격 | 공격을 끊지 않는 짧은 움찔 |
| Enrage | 150 | 페이즈 전환 | 떨림이 커지다 계단이 갈라지며 포효 → S2 자세 |
| Death | 180 | 사망 | 비명(32~93f 계단이 등을 타고 미끄러져 내려앉음) → 끊김(60~66f) → 힘 빠진 선 자세로 멈춤. 140f 이후 정지, 쓰러지지 않음 |
| Stairs_P2 | 120 | 덮어쓰기 루프 | 계단 4뼈만 사용. 2페이즈에서 공용 클립 위에 덮어 계단을 벌린 상태로 유지 |
| Preview_TutorialBoss_Claude | 약 2500 | 미리보기 | 전체 연결 확인용. 내보내기 제외 |

## Unity 적용 시

- 전장 약 3.3m, 키 약 3.8m(계단 포함). 41본(변형 40 + Root), 정점당 최대 4본. `AW_TutorialBoss_Claude_Rig`와 `TutorialBoss_Skin`만 내보내고 Preview 컬렉션은 제외한다. Generic, 루트 모션 끔. 정면은 Blender -Y.
- 휩쓸기 회전은 Root 뼈 회전에 들어 있다. 적용할 때 `TutorialBossAttack`의 임시 몸 회전(slamAngle, fallenAngle, 휩쓸기 body 회전)을 제거해야 회전이 겹치지 않는다.
- 패턴마다 단계가 달라 기존 EnemyAnimator(Windup·Attack·Recover 1세트)로는 부족하다. 보스 전용으로 패턴·타수·페이즈에 맞춰 위 표의 상태로 전환하는 연동이 필요하다. 2페이즈 공용 클립에는 계단 뼈 마스크 레이어로 Stairs_P2를 덮는다.
- 돌진 이동·도약 궤적·회전 재조준은 코드가 처리한다. 영상의 이동·예고 범위·벽은 비교용 연출이다.

## 검증

- 관절: 팔을 머리 위로 올리는 자세, 웅크리기, 몸통 비틀기, 내딛기로 변형 확인. 작은 돌 조각은 한 뼈에 고정해 형태를 유지하고, 관절에 걸친 큰 조각만 부드럽게 나눴다.
- 접지: 매 프레임 주먹·발이 바닥 아래로 가면 IK 목표를, 몸통이 닿으면 골반을 올리도록 굽기 단계에서 보정했다. 정점 기준 바닥 관통은 대부분 0.1m 이내다(2페이즈 착지 포효 한 구간 약 0.18m).
- 천: 허리천·등천·가슴천은 스프링 사슬로 늦게 따라오고 멈춘 뒤 가라앉는다. 허벅지·정강이·몸통·팔 캡슐과 바닥에 대해 밀어내기 충돌을 넣었다.
- 남은 점: 팔을 머리 위로 크게 올릴 때 어깨 밑 큰 돌 조각이 눌린다(견갑이 대부분 가림). 돌진 충돌로 엎어진 자세에서는 발끝이 살짝 뜰 수 있다. Unity 적용 후 실제 카메라에서 다시 확인이 필요하다.
