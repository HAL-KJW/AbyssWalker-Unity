# 카타나 v3 · 대시 중 발도와 마무리

[Blender 원본](Player_Katana_v3.blend) · [45도와 측면 영상](Player_Katana_45_v3.mp4) · [43클립 FBX](Player_Katana_v3.fbx) · [Unity 설정](../../../Assets/Data/SwapSkills/KatanaSwapMotion.asset)

## Unity에서 유지 시간 조절

1. Project에서 `Assets/Data/SwapSkills/KatanaSwapMotion.asset`을 선택한다.
2. Inspector의 **마무리 유지 시간 (초)** 을 바꾸고 **재생**을 누른다. 기본 0.4초, 0이면 즉시 납도한다. 대시와 납도 클립 자체의 속도는 유지한다.
3. **마무리 자세**로 끝 동작을 보거나 시간 막대를 끈다. 기본은 고정 측면이며 **쿼터뷰로**를 누르면 인물을 따라간다.

| 유지 시간 | 교체 시작부터 납도 시작까지 | 납도 종료 |
|---|---|---|
| 0초 | 0.45초 | 1.28초 |
| 0.4초 | 0.85초 | 1.68초 |
| 1초 | 1.45초 | 2.28초 |

[설정 코드](../../../Assets/Scripts/Weapon/SwapSkills/KatanaSwapMotion.cs)의 `GetSample(elapsed, out clipSeconds)`가 경과 시간에 맞는 클립과 그 안의 시각을 준다. [Inspector](../../../Assets/Editor/KatanaSwapMotionEditor.cs)는 이 결과로 [주인공과 소품이 포함된 교체 전용 FBX](../../../Assets/Art/Models/Player/Player_KatanaSwap_v3.fbx)를 별도 미리보기 씬에서 재생한다. 전진 곡선은 표시용이며 가로축은 대시 진행률, 세로축은 m다. **실제 플레이어 교체 입력·이동·피해 판정은 아직 연결하지 않았다.**

## Blender와 FBX

`Preview_Katana`를 재생한다. Blender 791프레임부터 정지 3연격, 859부터 검을 넣으며 일반 대시, **972부터 교체 대시**다. 교체 동작은 984에서 검이 나오기 시작하고 992 부근에서 정면을 통과한다. 999에서 자세를 잡고 1023부터 납도한다. 영상은 16.18초부터 교체 구간이다. Blender와 영상에 넣은 0.4초는 예시이며 Unity 설정만 바꿔도 미리보기에 바로 반영된다.

아래는 60fps, 클립 시작을 0으로 센다. FBX 이름의 마지막 `|` 뒤를 본다.

| 클립 | 동작과 연결 |
|---|---|
| `Katana_SwapDash` 0~27 | 검을 넣으며 출발해 5에서 닫는다. 12부터 다시 뽑고, 17~24에 전진하며 벤다. 약 19.92에서 정면을 지난다. 3m 시연 중 이때 약 1.98m 전진했다. 27에서 두 발을 딛는다. |
| 마무리 유지 | 위 클립의 끝 자세를 설정한 시간만큼 고정한다. 별도 반복 클립 없이 납도 첫 자세와 정확히 일치한다. |
| `Katana_SwapSheathe` 0~50 | 바깥으로 뻗은 검을 회수해 40에서 수납하고 50에서 `Katana_Idle`로 이어진다. |

- v2의 도착 후 `SwapDraw`를 없애고 베기를 `SwapDash`에 통합했다. 일반 `Dash`와 `SheatheDash`에서는 검을 뽑지 않는다. 시연의 교체 직전 동작은 `Sheathe` 22다. 실제 다른 장비에서 넘어오는 첫 자세는 Unity에서 확인한다.
- 리그 70본, [이동·감속·장착값](Player_Katana_v2.md#이동과-장착)과 [칼집](../Weapons/Prototype/README.md)은 유지했다. 오른손에 검, 왼손에 칼집을 고정한다. Blender 전방은 -Y, 위는 +Z다. Unity 미리보기 FBX는 Generic, Bake Axis Conversion 켬, 압축 끔, 전방 -Z, 위 +Y다. 루트는 고정이고 골반이 체중 이동을 맡는다.
- 실제 연결 시 전신 동작으로 재생하고 상체 피격과의 혼합을 확인한다. `SwapSkill.Blink`는 한 번에 위치를 바꾸므로 이동 도중 베는 연출은 시간에 따라 전진시키는 처리가 필요하다. 교체 거리, 판정, 취소 조건은 미정이다.
- 기본 공격의 `Slash1 → Slash2 → Slash3 → Sheathe` 순서와 시간은 유지했다. `WalkToSlash1 / JogToSlash1 / RunToSlash1`도 같은 첫 베기 보정을 쓴다. 누적 약 14.91 / 26.06 / 37.39프레임에 검 끝이 정면을 지난다. 이 시각은 애니메이션 비교용이다. 추가 베기 강화는 미정이다.

## 날 방향과 참고 영상

실제 소품 메시에서 밝은 `Ice` 쪽이 날이고 어두운 `Ink` 쪽이 등이다. 손 안에서 검을 따로 돌리지 않고 오른쪽 어깨부터 손까지 네 본의 회전을 고쳤다. 칼날을 따라 네 단면에서 검이 움직이는 방향과 날 방향을 비교했다. 아래 값은 끝에 가까운 단면에서 전진을 제외하고 단면에 투영한 속도와 날 방향의 각도 차이다. 0°에 가까울수록 날이 앞선다.

| 대표 시점 | v2 | v3 |
|---|---:|---:|
| 1타 15 | 148.6° | 1.6° |
| 2타 초반 22 | 102.0° | 0.6° |
| 2타 26 | 18.7° | 0.15° |
| 3타 37 | 172.7° | 2.7° |
| 교체 20 | 178.8° | 5.2° |

교체 20에 시연 전진까지 더하면 약 2.9°다. 검을 빼고 넣는 구간과 방향 전환점은 베기로 세지 않는다.

- [요청한 장면의 공개 애니메이션 발췌](https://gifdb.com/gif/zoro-vs-kuma-shishi-sonson-l568n6s1du02tlam.html)에서 34~38프레임의 빠른 통과, 39~41의 화면 전환과 42~84에 남는 마무리 실루엣을 봤다. 전진 중에 짧게 베고 도착한 자세를 길게 읽히게 했다.
- [게임 발도](https://wavu.wiki/w/images/c/c6/T8-p2-victor-iai.2.mp4)의 82~87 가속, 92~101 마무리, 107~112 복귀와 [방향 전환](https://wavu.wiki/w/images/4/48/T8-p2-victor-iai.1%2C1.mp4)의 95~113에서 어깨가 반대로 도는 흐름을 봤다. [달리기 측면](https://mixkit.co/free-stock-video/bodybuilder-running-on-a-treadmill-36691/)의 0~20에서 팔과 몸통이 교대로 움직이는 리듬을 비교했다. 기존 이동 자세는 유지했다. 모두 무음으로 관찰했다.
- [검증 결과와 남은 항목](../../WORK_HISTORY.md#카타나-날-방향과-교체-발도-v3)을 참고한다. 비교 영상은 `D:\AW_Temp\KatanaEdge_20261224`의 `Katana_Swap_v3.mp4`, `Katana_Unity_Hold.mp4`, `Katana_Edge_Compare.mp4`다.
