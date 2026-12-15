# 돌격형 모션 v2

[모션 파일](Enemy_Charger_Motion_v2.blend)의 AW_Charger_Motion 씬에서 스페이스바로 Preview_Charger를 재생한다. 60fps 제자리 동작이다. [영상](Enemy_Charger_Preview_v2.mp4)의 바닥 이동과 예고선은 비교용이다. [기존 v1](Enemy_Charger_Preview.mp4)은 비교용으로 보관한다.

추격은 네 발로 달리고 공격은 낮게 한 번 도약한다. Strike 기준 75프레임에 양 앞발, 81프레임에 양 뒷발이 닿는다. 도약 높이는 뼈의 움직임으로 표현한다. 이동과 판정은 지면의 직선 경로를 유지한다.

| 동작 | 길이 | 연결 미리보기 시작 프레임 |
|---|---|---|
| Idle 대기 | 2.4초 | 1 |
| Chase 추격 | 26/60초 | 89, 370 |
| Windup 앞발 긁기·웅크리기 | 0.8초 | 184, 437 |
| Charge 도약 | 26/60초 | 232, 485 |
| Recover 착지·회복 | 1.2초 | 258, 511 |
| Hit 피격 | 32/60초 | 331 |
| Death 쓰러지기 | 1.6초 | 584 |

## Unity 적용 시

- 임시 전장 2.2m, 높이 약 1.32m. 37본, 정점당 최대 4본. AW_Charger_Rig와 Charger_Skin만 내보낸다. 위치 키를 포함해 Generic으로 굽고 루트 모션은 끈다.
- Strike는 공격 전체를 잇는 확인용 클립이다. 49프레임에 돌진, 75프레임에 제동이 시작된다. 분할 클립을 쓰면 Strike와 Preview_Charger는 제외한다.
- 기존 EnemyAnimator는 Windup에 Strike를 시작하고 Recover에서 배속만 바꾼다. 돌격형은 Windup → Attack → Recover에 맞춰 분할 클립으로 전환하도록 연동이 필요하다. 벽에 막히면 Charge가 끝나기 전에도 Recover로 짧게 섞어 넘어간다.
- 추격 속도 2.5m/s 기준. 최대 돌진 시간은 7m ÷ 16m/s = 0.4375초이며, 영상은 60fps에서 가장 가까운 26프레임 간격을 사용했다. 실제 이동·판정은 기존 AI가 처리한다.
