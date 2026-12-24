# 돌격형 모션 v3

Blender 제작본이다. Unity에는 아직 v2가 적용돼 있다. 외형·가중치·37본은 [리깅본](Enemy_Charger_Rig_v1.blend)과 같다.

- [모션 파일](Enemy_Charger_Motion_v3.blend): AW_Charger_Motion 씬에서 스페이스바로 Preview_Charger 재생. 60fps 제자리 동작이며 타임라인 마커로 구간을 구분한다.
- [Unity용 FBX](Enemy_Charger_v3.fbx): 리그·스킨과 7개 클립만 포함. 확인용 Strike·Preview_Charger는 제외했다.
- [미리보기](Enemy_Charger_Preview_v3.mp4) · [v2 비교 영상](Enemy_Charger_Compare_v2_v3.mp4)(왼쪽 v2, 오른쪽 v3, 위 쿼터뷰, 아래 측면. 정상 속도 뒤에 추격·공격 0.25배속).

영상은 Unity Animator의 블렌드 트리와 0.1초 교차 페이드를 Blender 밖에서 흉내 낸 것이다. 가속·정지 20m/s²는 프리팹 값을 쓴 가정이며 실제 플레이 영상이 아니다. v2는 현재 블렌드 기준 2.5m/s, v3는 권장값 8m/s로 재생했다. 검토는 영상을 구간별 프레임으로 펼쳐 진행했고 실시간 체감은 직접 확인이 남는다.

## 클립

| 클립 | 프레임(60fps) | 길이 | 반복 | 주요 시점(클립 시작 0프레임) |
|---|---|---|---|---|
| Idle | 0~144 | 2.4초 | O | 40 왼쪽 훑기, 89 고개를 짧게 꺾음, 60~74 오른앞발 고쳐 딛기 |
| Chase | 0~24 | 0.4초 | O | 왼뒷발 0, 오른뒷발 3, 왼앞발 10, 오른앞발 13.5 착지. 21.5~24 네 발 뜸 |
| Windup | 0~48 | 0.8초 | X | 0~8 제동, 13~16 앞발 들기, 19 내려찍고 28까지 긁기, 39~45 웅크려 떨기 |
| Charge | 0~26 | 0.4333초 | X | 1~2 뒷발 이륙, 13~19 최고점, 26 양 앞발 착지 |
| Recover | 0~72 | 1.2초 | X | 6 뒷발 착지, 12~16 가장 낮게 눌림, 29~54 고개 털기, 25~66 네 발 차례로 고쳐 딛기 |
| Hit | 0~32 | 0.5333초 | X | 3~5 충격, 25.6에서 Chase 0프레임과 발 순서가 이어짐 |
| Death | 0~96 | 1.6초 | X | 4~12 앞다리 꺾임, 30~34 옆으로 쓰러짐, 60 마지막 발버둥, 76 정지 |

Windup·Charge·Recover·Hit·Death·Idle 길이와 공격 접점(이어 붙였을 때 48·74·80프레임, v2 표기로 49·75·81)은 v2와 같다. Chase만 26 → 24프레임이다.

## Unity에 적용할 때

AI·판정·밸런스 수치는 바꾸지 않는다.

1. 기존 `Assets/Art/Models/Enemies/돌격형/Enemy_Charger.fbx`를 같은 이름으로 교체한다. `.meta`를 유지하면 클립 연결이 남는다. 재질·텍스처·Animator 상태는 그대로 쓴다. Generic, 루트 모션 끔.
2. 임포트 설정의 Chase 마지막 프레임을 26 → **24**로 바꾼다. 그대로 두면 반복 지점이 어긋난다.
3. Animator의 Locomotion 블렌드 트리에서 Chase 기준값을 2.5 → **8**로 바꾼다. 새 보폭은 8m/s에 맞췄다. moveSpeed를 바꾸면 Chase의 Time Scale을 `moveSpeed ÷ 8`로 맞추고 기준값도 같은 속도로 둔다.
4. EnemyAnimator의 공격 0.8초, 돌진 0.4333초, 회복 1.2초, 사망 1.6초, 교차 페이드 0.1초는 그대로 둔다.
5. Animation Compression의 회전·위치 오차가 0.5다. 발이 떨리면 0.1 이하로 낮춰 비교한다.

## 알아둘 점

- 피격은 달리면서 맞는 상황에 맞춰 네 발이 계속 달린다. 현재 AI는 피격 중에도 이동하므로 v2처럼 발을 고정하면 8m/s로 미끄러진다. 멈춰 있는 적이 맞으면 제자리에서 발을 구르게 보인다.
- 출발 가속 0.4초 동안은 Idle과 Chase가 섞여 발이 조금 미끄러진다. 돌진 첫 0.1초도 교차 페이드 때문에 이륙 자세가 조금 부드러워진다.
- 도약 높이는 뼈로 표현한다. 실제 이동과 판정은 지면 직선 경로다.

## 분석한 참고 영상

브라우저에서 구간별로 프레임을 펼쳐 자세와 순서를 확인했다. 느린 영상이라 실제 초가 아닌 한 보폭·체공 시간 대비 비율로 쟀다.

| 영상 | 확인한 점 | 반영 |
|---|---|---|
| [개 측면 갤럽](https://www.youtube.com/watch?v=eYnrGFJrI20) | 앞발 둘 → 몸이 모이며 뜸 → 뒷발 둘 → 몸이 펴짐. 앞발로 버틸 때 엉덩이가 어깨보다 높음 | Chase의 발 순서, 골반·가슴의 엇갈린 상하 움직임 |
| [치타 측면 달리기](https://www.youtube.com/watch?v=hCzTwy18H1I) | 등이 말렸다 펴지며 보폭을 만들고 머리는 덜 흔들림 | 척추 굽힘, 가면 각도 안정 |
| [호랑이 도약](https://www.youtube.com/watch?v=vJ7bpG9ciz0) | 상체를 들며 뒷다리를 끝까지 폄. 내려올 때 머리가 아래로 기울고 앞발 착지 뒤 체공의 약 1/3 만에 뒷발이 앞발 가까이 닿음 | Charge·Recover의 몸 기울기와 착지 순서 |
| [새끼 코뿔소 달리기](https://www.youtube.com/watch?v=x3oEt3ID1ns) | 무거운 몸은 머리를 낮게 두고 상하 폭이 작음 | 낮은 머리, 절제한 상하 폭 |
| [Dauntless 몬스터 릴](https://www.youtube.com/watch?v=0eEXC7YnCPg) | 뿔 달린 네발 몬스터가 공격 전에 머리와 앞몸을 들었다 내리꽂고, 꼬리는 늦게 따라옴 | Windup의 고개 들기·앞발 찍기, 천의 지연 |

## 이전 버전

[v2 모션](Enemy_Charger_Motion_v2.blend) · [v2 영상](Enemy_Charger_Preview_v2.mp4) · [v1 모션](Enemy_Charger_Motion_v1.blend) · [v1 영상](Enemy_Charger_Preview.mp4). v2는 추격 2.5m/s 기준이다.
