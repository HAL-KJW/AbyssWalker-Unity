# 망각자 · 튜토리얼 근접형

## 애니메이션

[Blender 작업본](../../Models/Enemies/망각자/Enemy_Melee_Motion_v1.blend) · [연결 영상](../../Models/Enemies/망각자/Enemy_Melee_Preview.mp4)

AW_Melee_Motion 씬에서 스페이스바로 AW_Melee_Preview를 재생한다. 60fps, 1~527프레임이다. 추격과 전환은 제자리에서 재생한다.

| 개별 액션 | 액션 프레임 | 미리보기 시작 | 동작 |
| --- | --- | --- | --- |
| AW_Melee_Idle | 1~145 | 1 | 몸을 낮추고 무게중심을 흔든다. |
| AW_Melee_Chase | 1~37 | 145, 371 | 초속 3.5m 기준으로 양팔을 엇갈려 흔든다. |
| AW_Melee_Strike | 1~85 | 253 | 왼주먹을 들어 내리친다. 37프레임에 타격하고 0.8초 동안 회복한다. |
| AW_Melee_Hit | 1~27 | 337 | 상체가 비틀리며 뒤로 젖혀진다. |
| AW_Melee_Death | 1~85 | 443 | 무릎을 꿇고 주먹을 짚은 뒤 고개를 떨군다. |

대기와 추격은 마지막 키가 첫 키와 같다. 미리보기 타격은 289프레임이다. 천은 9개 뼈에 지연 동작을 구워 넣었다. 미리보기의 전환은 Blender에서 만든 예시이며 Unity 전환은 별도 설정이 필요하다.

## 리깅

[리깅 작업본](../../Models/Enemies/망각자/Enemy_Melee_Rig_v1.blend) · [테스트 자세](../../Models/Enemies/망각자/Enemy_Melee_Rig-Test.png)

Blender에서 AW_Melee_Rig 씬의 리그를 선택하고 액션 편집기에서 QA_Melee_Flex를 열면 13프레임 다리 들기, 37프레임 왼팔 뻗기, 61프레임 오른팔 뻗기를 확인할 수 있다. 1·73프레임은 기본 자세다.

[Tripo 모델 원본](../../Models/Enemies/망각자/Enemy_Melee_Tripo_v1.glb) · [Tripo 렌더](../../Models/Enemies/망각자/Enemy_Melee_Tripo_v1.png) · [Blender 비교 파일](../../Models/Enemies/망각자/TutorialMelee-Compare-v1.blend)

![망각자 삼면도](00-Turnaround-v1.png)

Tripo 멀티뷰에는 아래 네 장을 각각 넣는다.

| 앞 | 왼쪽 | 오른쪽 | 뒷면 |
| --- | --- | --- | --- |
| ![앞](01-Front.png) | ![왼쪽](02-Left.png) | ![오른쪽](03-Right.png) | ![뒷면](04-Back.png) |

오른쪽은 추가로 생성한 시안이다. 어깨와 주먹 크기는 삼면도 정면을 기준으로 본다.

[일반 적 3종 원화](../TutorialEnemies-v1.png) · [Blender 렌더](../TutorialMelee-Model-v1.png) · [Blender 원본](../../TutorialMelee-v1.blend)
