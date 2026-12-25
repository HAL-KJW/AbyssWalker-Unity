# 하체 모션 · Claude 공통 개선

라이플 v3, 카타나 v6, 권총 v1, 단검 v1이 함께 쓰는 보행 규칙과 Unity 연결 방법이다.

| 무기 | 원본 | 비교 영상 |
|---|---|---|
| 라이플 | [v3 Blender](Player_Rifle_Claude_v3.blend) · [66클립 FBX](Player_Rifle_Claude_v3.fbx) | [v2와 비교](Player_Rifle_Claude_v3_Compare.mp4) |
| 카타나 | [v6 Blender](Player_Katana_Claude_v6.blend) · [43클립 FBX](Player_Katana_Claude_v6.fbx) | [v5와 비교](Player_Katana_Claude_v6_Compare.mp4) |
| 권총 | [v1 Blender](Player_Pistol_Claude_v1.blend) · [21클립 FBX](Player_Pistol_Claude_v1.fbx) | [기존과 비교](Player_PistolDagger_Claude_v1_Compare.mp4) |
| 단검 | [v1 Blender](Player_Dagger_Claude_v1.blend) · [20클립 FBX](Player_Dagger_Claude_v1.fbx) | 위 영상 뒷부분 |

영상은 왼쪽이 이전, 오른쪽이 개선이다. 실제 속도 뒤에 주요 구간을 1/4 속도로 붙였다. Blender에서 Unity 재생 방식을 흉내 낸 화면이다.

## 원인과 수정

| 항목 | 이전 | 개선 |
|---|---|---|
| 대기 발끝 | 15~22도, 카타나 뒷발 약 40도 벌어짐 | 앞발 5~6도, 뒷발 18~26도 |
| 무릎 | 바깥으로 13~17도 | 발끝과 같은 방향 |
| 달리기 발끝 | 정면에서 크게 벌어짐 | 약 4도, 중심선에서 4~7cm |
| 접지 발 | 라이플·카타나 조깅에서 평균 1.43mm/프레임 미끄러짐 | 클립 안에서 0mm |
| 권총·단검 걸음 | 발은 초속 0.9m인데 몸은 5m로 이동. 옆 방향 발놀림이 반대 | 조깅 5m/s, 달리기 8m/s에 맞춘 8방향 |

라이플 v3와 카타나 v6는 [v2](Player_Rifle_Claude_v2.md)·[v5](Player_Katana_Claude_v5.md)의 상체와 타격 시각, 클립 이름·길이를 유지한다. 연결 전 클립과 상체 설명은 그 문서를 따른다.

## 권총·단검

- 권총: 이동 중에는 총을 낮추고, 쏘면 바로 올려 0.45초 유지한 뒤 내린다. 재장전은 총을 눈높이에 두고 왼손만 허리에 다녀온다. 구르기는 웅크림 → 손 → 어깨와 등 → 앉음 → 일어섬 순서다.
- 단검: 앞뒤로 넓고 낮은 자세에서 몸통을 크게 비틀어 역수로 벤다. 서 있으면 발과 골반까지 쓰고, 이동 중에는 상체만 벤다. 피해는 기존처럼 입력 즉시 들어가며 칼은 약 0.07초 뒤 정면을 지난다.

## Unity 연결

- [WeaponMotions](../../../Assets/Data/Weapons/WeaponMotions.asset)에서 권총·단검·라이플·카타나를 각각 Codex(기존)와 Claude(개선) 중에서 고른다. 플레이 중에도 바뀐다.
- 라이플·카타나는 교체표(AnimatorOverrideController)로 클립만 바꾼다. 권총·단검은 [Player.controller](../../../Assets/Art/Models/Player/Player.controller)의 `Claude_` 상태를 쓴다. 기존 상태는 그대로다.
- [GameCore 프리팹](../../../Assets/Preferbs/Core/GameCore.prefab) 플레이어의 `PlayerCombatAnimator` → Claude 모션에서 조준 유지 시간, 상체 자세를 올리고 푸는 시간, 하체 연결 시간, 옆걸음이 뒷걸음으로 바뀌는 각도(112.5도)와 여유(6도)를 조절한다.
- 옆걸음(90도)과 뒷걸음(135도)은 골반 방향이 반대라 그대로 섞으면 발이 바닥 아래로 9cm 내려가고 초속 2.3~3.7m로 밀렸다. 가까운 쪽 걸음만 쓰고 남는 각도는 [TorsoStabilizer](../../../Assets/Scripts/Player/TorsoStabilizer.cs)가 하체만 돌려 맞춘다. 이동하며 쏘거나 장전할 때 상체가 정면을 보게 하는 것도 이 스크립트다.

## 검사 결과

- FBX를 빈 장면에 다시 불러와 비교한 관절 위치 차이는 최대 0.02mm다. 70본 계층과 기본 자세는 원본과 같다.
- 몸통·허벅지 겉면을 단순화한 표로 3프레임마다 검사했다. 팔이나 총이 3cm 넘게 들어가는 곳은 라이플 달리기 3.4cm, 권총 재장전 소매 6.3cm(점 4개), 구르기에서 웅크릴 때 9.2cm다. 코트 천끼리의 겹침은 포함하지 않는다.
- 게임 확인은 [검증 기록](../../WORK_HISTORY.md#하체-모션과-권총단검-claude-버전) 참고.

## 남은 한계

- 옆걸음에서 뒷걸음으로 넘어가는 약 0.1초 동안 발이 최대 약 8cm 바닥에 잠길 수 있다.
- 달리기 시작과 급회전 직후에는 여러 방향이 잠깐 섞여 발이 조금 밀린다.
- 달릴 때 코트 자락이 크게 퍼지는 것은 이전 버전과 같다.

## 참고 영상

소리 없이 재생하며 구간을 프레임 단위로 봤다.

- [달리기 정면](https://www.youtube.com/watch?v=wFC2LMqL3x8)·[측면](https://www.youtube.com/watch?v=Jd8Jijb7jZY): 발이 몸 중심선 가까이 딛고 발끝은 거의 정면, 발목이 엉덩이 쪽으로 접혔다가 무릎이 앞으로 나온다.
- [라이플 옆 달리기 모션 캡처](https://www.youtube.com/watch?v=SkWYFyrA1Wo): 골반은 진행 방향으로 돌고 상체는 조준 방향을 유지한다.
- [뒤로 달리기](https://www.youtube.com/watch?v=TdEd-l6MPaI): 일부 구간만 확인. 자세가 낮고 보폭이 짧다.
- [권총 걷기에서 달리기](https://www.youtube.com/watch?v=SiB0e7aFekA): 상체는 안정되고 무릎을 굽힌다.
- [권총 재장전](https://www.youtube.com/watch?v=Hgdq1FBYTUE): 총은 눈높이, 왼손만 허리로 간다.
- [단검 모션 캡처](https://www.youtube.com/watch?v=zazFy9vQlYI)·[역수 단검](https://www.youtube.com/watch?v=xnEpFD5Z4Tk): 낮고 넓은 자세와 큰 몸통 회전.
- [앞구르기](https://www.youtube.com/watch?v=MWHP6Z5HRkU): 손, 어깨와 등, 앉음, 무릎, 일어섬 순서.
