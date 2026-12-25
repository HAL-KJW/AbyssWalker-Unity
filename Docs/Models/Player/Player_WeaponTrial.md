# 라이플·카타나 플레이 테스트

[교체 순보 영상](Player_KatanaStep.mp4) · [순보 도입 전 무기 영상 12.33초](Player_WeaponTrial.mp4) · [잔상 검증](../../WORK_HISTORY.md#순보-몸-잔상) · [순보 판정 검증](../../WORK_HISTORY.md#카타나-교체-순보)

순보 영상은 6m·0.32초 이동, 적과 금색 상자 통과, 기둥 앞 정지, 3m·0.16초 옆 방향 이동 순서다. 검사용 적을 사용했다. 기존 무기 영상은 0초 라이플, 3.13초 이전 교체 발도, 5.18초 정지 연격, 6.92초 이동 연격, 8.75초 달리기, 10.67초 보스전 순서다.

## 실행

1. Unity 에디터에서 [SampleScene](../../../Assets/Scenes/SampleScene.unity)을 열고 Play한다. 게임 뷰에 포커스를 둔다.
2. **F1**로 개발자 메뉴를 열고 무기 장착의 **라이플·카타나**를 누른다. 샘플 방은 방 이동의 **OblivionV2 (샘플)**이다. F1로 메뉴를 닫는다.
3. 샘플 방에서는 **W+A**로 다리를 건넌다. 마우스로 조준하고 왼쪽 버튼을 눌러 연사한다. **R**은 장전, **Shift**는 달리기, **Space**는 대시다.
4. **Q**로 카타나를 뽑으며 순보한다. 납도한 뒤 왼쪽 버튼을 한 번 누르면 3연격을 쓴다. 누르고 있으면 다음 연격이 이어진다. 교체 대기시간이 끝나면 **Q**로 라이플을 다시 들고 탄창을 채운다.
5. 개발자 메뉴의 **보스방**으로 현재 장비를 들고 보스전에 들어갈 수 있다. Play를 다시 시작하면 기본 권총·단검으로 돌아간다.

개발자 메뉴는 에디터와 개발 빌드 전용이다. [DevMenuData](../../../Assets/Data/Dev/DevMenuData.asset)의 Loadouts가 [라이플·카타나 묶음](../../../Assets/Data/Loadouts/Loadout_RifleKatana.asset)을 가리킨다. 허브 무기대도 같은 묶음을 지급한다. 해금과 계열 강화는 별도 작업이다.

## 조절할 곳

아래 수치는 테스트용이다. 교체 거리와 피해, 공격 중 이동량, 회피로 취소할 수 있는 구간은 최종 기획에서 다시 정한다.

| 위치 | 항목 |
|---|---|
| [WeaponMotions](../../../Assets/Data/Weapons/WeaponMotions.asset) | 권총·단검·라이플·카타나 모션을 각각 Codex(기존)와 Claude([하체 개선판](Player_LegMotion_Claude.md)) 중에서 고른다. 플레이 중에도 바로 바뀌고 Play를 멈춰도 유지된다. |
| [RifleTrial](../../../Assets/Data/Weapons/RifleTrial.asset) | 발당 피해 4, 간격 0.13초, 탄창 24발, 장전 0.8초 |
| [KatanaTrial](../../../Assets/Data/Weapons/KatanaTrial.asset) | 1타 기준 피해 13, 범위 1.85m, 120도, 3타 한 묶음에 스태미나 20, 정지 기준 1.4초 |
| [KatanaDraw](../../../Assets/Data/SwapSkills/KatanaDraw.asset) | 순보 거리 6m, 순보 시간 0.32초, 경로 좌우 판정 폭 각 0.65m. 거리와 시간은 별개다. |
| [KatanaSwapMotion](../../../Assets/Data/SwapSkills/KatanaSwapMotion.asset) | 마무리 유지 시간(현재 0.2초)과 납도 재생 속도(현재 2배)를 따로 조절한다. 교체 후 칼을 넣는 데 1배는 약 0.83초, 2배는 약 0.42초가 걸린다. 일반 3연격은 그대로다. 미리보기의 발도 구간은 원본 0.45초이며 게임에서는 순보 시간에 맞춰 재생한다. |
| [WeaponTrial 프리팹](../../../Assets/Preferbs/WeaponTrial.prefab) | Weapon Trial의 조준 유지, 소품과 이동 기준 속도. Katana Combo의 Cuts와 Draw에서 궤적 시작·접촉·끝 프레임, 색·너비·잔상 시간, 피해 배율과 불꽃 크기를 조절한다. |
| WeaponTrial → Blade Trail → 순보 몸 잔상 | 잔상 수 4개, 잔상 유지 시간 0.14초, 잔상 농도 0.74. 농도 0은 몸 잔상만 끈다. 소멸 간격 0.07초와 각 잔상이 흐려지는 시간 0.14초도 조절할 수 있다. |
| [잔상 재질](../../../Assets/Art/Models/Player/Trial/M_BladeTrail.mat) | 빛 세기와 밝은 날의 두께, 안쪽 농도. 프리팹의 Blade Trail에서 검 안쪽·바깥쪽 길이와 불꽃 수, 총구 섬광을 바꾼다. |

## 연결

- [라이플 v1](Player_WeaponMotion_v1.md)과 [카타나 v4](Player_Katana_v4.md)의 Generic 본 경로를 유지한다. [전용 컨트롤러](../../../Assets/Art/Models/Player/Trial/WeaponTrial.controller)에서 Jog·Run 8방향을 섞는다. 라이플은 이동 조준 위에 FireUpper를 더하고 장전은 Upper에서 재생한다. 카타나는 전신 Slash를 쓴다. 피격은 두 손 간격을 지키도록 등·가슴·목·머리에만 더한다. 회피가 최상위다.
- 라이플은 오른손 소품의 Rifle_Muzzle을 쓴다. 사격 시 이번 프레임의 자세가 나온 뒤 수평 방향을 맞추고 기존 커서 조준으로 탄환을 보낸다. 플레이어와 총구 사이에 벽이 있으면 그 자리에서 충돌을 처리한다.
- 카타나의 검은 오른손, 칼집은 왼손에 붙인다. 입력 시 스태미나를 한 번 소모한다. 정지 3연격은 60fps 누적 15·26·37프레임, 전진 Jog는 준비 7프레임, Run은 5프레임을 더한다. 1·2·3타 배율은 1·1·1.5배, 교체는 1.5배다. 교체는 스태미나를 쓰지 않는다.
- 기본 연격은 각 접촉 시각에 정면 부채꼴을 검사한다. 교체 발도는 실제로 지나간 구간에 있는 적과 파괴물을 각각 한 번 때리고 통과한다. 도착 지점이 살아남은 적이나 파괴물 안이면 지나온 쪽의 빈자리로 물러난다. 벽·기둥과 바닥이 끊긴 곳에서는 멈춘다. 교체 중에도 피격된다.
- 순보 중 이동 거리에 따라 몸의 자세를 남긴다. 순보 시간이 끝난 뒤 유지 시간만큼 기다렸다가 출발점부터 소멸 간격을 두고 흐려진다. 기본 4개가 모두 생기면 마지막 잔상은 순보 종료 후 0.49초에 사라진다.
- Draw의 Frames 중 X와 Z는 검 잔상의 시작과 끝이다. Y는 기본 연격에서만 피해 시각으로 쓴다. 빛과 잔상에는 판정이 없다. 회피·무기 전환·방 이동·사망 시 남은 판정을 지운다.

## 효과 참고

공식 스토어에 실린 무음 전투 클립을 원속도와 0.25배속으로 비교했다. 프레임 번호는 각 클립의 시작을 0으로 센다. 프로젝트에는 직접 만든 메시와 URP 셰이더만 넣었다.

- [Hades II](https://store.steampowered.com/app/1145350/Hades_II/) [전투 클립](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1145350/extras/9eb5e37616fb72c42d6c8e8e918f78d8.webm) 60fps. 80~86의 굵은 금빛 호가 90~94에 실처럼 얇아진다. 칼날 쪽의 밝은 선을 남기고 안쪽 투명도를 먼저 줄였다.
- [Curse of the Dead Gods](https://store.steampowered.com/app/1123770/Curse_of_the_Dead_Gods/) [전투 클립](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1123770/extras/091fa6abdaac788e67b4582c2259971a.webm) 20fps. 169~170에서 접촉점이 밝아지고 171~174에는 가는 빛이 흩어진다. 맞은 곳에만 작은 불꽃을 더하고 3타는 크게 했다.
- [Warm Snow](https://store.steampowered.com/app/1296830/Warm_Snow/) [전투 클립](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1296830/extras/52d1de9c2cb4bd3f262a3df2cd56f5f9.webm) 약 16.67fps. 18~20의 흰 선과 21~32의 붉은 수직 효과가 서로 구분된다. 여기서는 청록·푸른 은색·금색으로 연격을 나누고 붉은색을 교체 발도에만 썼다. 보스 예고가 보이도록 화면 전체 섬광과 바닥 장판은 쓰지 않았다.
