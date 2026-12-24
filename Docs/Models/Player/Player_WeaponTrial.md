# 라이플·카타나 플레이 테스트

[Unity 플레이 영상 12.33초](Player_WeaponTrial.mp4) · [검증 기록](../../WORK_HISTORY.md#라이플과-카타나-unity-플레이-테스트)

게임 카메라의 캐릭터 주변 500×500 영역을 60fps로 담았다. 가상 입력과 검사용 적을 쓴 구간을 연결했다. 0초 라이플, 3.13초 교체 발도, 5.18초 정지 연격, 6.92초 이동 연격, 8.75초 달리기, 10.67초 보스전 순서다.

## 실행

1. Unity 에디터에서 [SampleScene](../../../Assets/Scenes/SampleScene.unity)을 열고 Play한다. 게임 뷰에 포커스를 둔다.
2. 첫 방을 완료하기 전에 회피를 끝내고 **F6**을 한 번 누른다. 샘플 방 다리에서 라이플을 든다. F7을 먼저 눌렀다면 그 방에서 장비만 바뀐다.
3. **W+A**로 다리를 건넌다. 마우스로 조준하고 왼쪽 버튼을 눌러 연사한다. **R**은 장전, **Shift**는 달리기, **Space**는 대시다.
4. **Q**로 카타나를 뽑으며 돌진한다. 납도한 뒤 왼쪽 버튼을 한 번 누르면 3연격을 쓴다. 누르고 있으면 다음 연격이 이어진다. 교체 대기시간이 끝나면 **Q**로 라이플을 다시 들고 탄창을 채운다.
5. **F8**로 현재 장비를 들고 보스전에 들어갈 수 있다. Play를 다시 시작하면 기본 권총·단검으로 돌아간다.

F6은 에디터와 개발 빌드 전용이다. [튜토리얼 던전](../../../Assets/Data/Dungeons/Dungeon_Tutorial.asset)의 Weapon Trial이 테스트 장비를 가리킨다. 허브의 지급·해금, 다음 런 시작과 계열 강화는 별도 작업이다.

## 조절할 곳

아래 수치는 테스트용이다. 교체 거리와 피해, 공격 중 이동량, 회피로 취소할 수 있는 구간은 최종 기획에서 다시 정한다.

| 위치 | 항목 |
|---|---|
| [RifleTrial](../../../Assets/Data/Weapons/RifleTrial.asset) | 발당 피해 4, 간격 0.13초, 탄창 24발, 장전 0.8초 |
| [KatanaTrial](../../../Assets/Data/Weapons/KatanaTrial.asset) | 1타 기준 피해 13, 범위 1.85m, 120도, 3타 한 묶음에 스태미나 20, 정지 기준 1.4초 |
| [KatanaDraw](../../../Assets/Data/SwapSkills/KatanaDraw.asset) | 기준 전진 거리 3m. 벽이나 적을 만나면 짧아진다. |
| [KatanaSwapMotion](../../../Assets/Data/SwapSkills/KatanaSwapMotion.asset) | 마무리 유지 시간 기본 0.4초와 전진 곡선. Inspector 미리보기와 플레이에서 같은 곡선과 유지 시간을 읽는다. |
| [WeaponTrial 프리팹](../../../Assets/Preferbs/WeaponTrial.prefab) | Weapon Trial의 Test Key, 조준 유지, 소품과 이동 기준 속도. Katana Combo의 Cuts와 Draw에서 궤적 시작·접촉·끝 프레임, 색·너비·잔상 시간, 피해 배율과 불꽃 크기를 조절한다. |
| [잔상 재질](../../../Assets/Art/Models/Player/Trial/M_BladeTrail.mat) | 빛 세기와 밝은 날의 두께, 안쪽 농도. 프리팹의 Blade Trail에서 검 안쪽·바깥쪽 길이와 불꽃 수, 총구 섬광을 바꾼다. |

## 연결

- [라이플 v1](Player_WeaponMotion_v1.md)과 [카타나 v4](Player_Katana_v4.md)의 Generic 본 경로를 유지한다. [전용 컨트롤러](../../../Assets/Art/Models/Player/Trial/WeaponTrial.controller)에서 Jog·Run 8방향을 섞는다. 라이플은 이동 조준 위에 FireUpper를 더하고 장전은 Upper에서 재생한다. 카타나는 전신 Slash를 쓴다. 피격은 두 손 간격을 지키도록 등·가슴·목·머리에만 더한다. 회피가 최상위다.
- 라이플은 오른손 소품의 Rifle_Muzzle을 쓴다. 사격 시 이번 프레임의 자세가 나온 뒤 수평 방향을 맞추고 기존 커서 조준으로 탄환을 보낸다. 플레이어와 총구 사이에 벽이 있으면 그 자리에서 충돌을 처리한다.
- 카타나의 검은 오른손, 칼집은 왼손에 붙인다. 입력 시 스태미나를 한 번 소모한다. 정지 3연격은 60fps 누적 15·26·37프레임, 전진 Jog는 준비 7프레임, Run은 5프레임을 더한다. 교체는 20프레임 부근에서 벤다. 1·2·3타 배율은 1·1·1.5배, 교체는 1.5배다. 교체는 스태미나를 쓰지 않는다.
- 궤적은 검의 실제 양 끝을 기록한다. 피해는 각 접촉 시각에 기존 부채꼴로 한 번 계산한다. 같은 적의 여러 충돌체를 한 번으로 세고, 남은 빛과 불꽃에는 판정이 없다. 회피·무기 전환·방 이동·사망 시 남은 판정을 지운다.

## 효과 참고

공식 스토어에 실린 무음 전투 클립을 원속도와 0.25배속으로 비교했다. 프레임 번호는 각 클립의 시작을 0으로 센다. 프로젝트에는 직접 만든 메시와 URP 셰이더만 넣었다.

- [Hades II](https://store.steampowered.com/app/1145350/Hades_II/) [전투 클립](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1145350/extras/9eb5e37616fb72c42d6c8e8e918f78d8.webm) 60fps. 80~86의 굵은 금빛 호가 90~94에 실처럼 얇아진다. 칼날 쪽의 밝은 선을 남기고 안쪽 투명도를 먼저 줄였다.
- [Curse of the Dead Gods](https://store.steampowered.com/app/1123770/Curse_of_the_Dead_Gods/) [전투 클립](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1123770/extras/091fa6abdaac788e67b4582c2259971a.webm) 20fps. 169~170에서 접촉점이 밝아지고 171~174에는 가는 빛이 흩어진다. 맞은 곳에만 작은 불꽃을 더하고 3타는 크게 했다.
- [Warm Snow](https://store.steampowered.com/app/1296830/Warm_Snow/) [전투 클립](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1296830/extras/52d1de9c2cb4bd3f262a3df2cd56f5f9.webm) 약 16.67fps. 18~20의 흰 선과 21~32의 붉은 수직 효과가 서로 구분된다. 여기서는 청록·푸른 은색·금색으로 연격을 나누고 붉은색을 교체 발도에만 썼다. 보스 예고가 보이도록 화면 전체 섬광과 바닥 장판은 쓰지 않았다.
