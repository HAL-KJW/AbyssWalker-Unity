# 전투 테스트용 임시 소품

각 .blend에서 부위별 메시와 재질을 수정한다. 같은 이름의 .fbx는 [Unity 플레이 테스트](../../Player/Player_WeaponTrial.md)에 사용한다. 정식 디자인은 미정이다.

| 파일명 | 손잡이 루트 | 끝점 | Blender 로컬 좌표(m) | 삼각형 |
|---|---|---|---|---|
| Rifle_Test_v1 | Rifle_Grip | Rifle_Muzzle | (0, -0.760, 0.112) | 648 |
| Katana_Test_v1 | Katana_Grip | Katana_Blade | (0, -1.078, 0.0924) | 762 |

- 원점은 손잡이 중심, 스케일 1, Blender 전방 -Y, 위 +Z. FBX 내보내기는 -Z Forward, Y Up. Unity에서는 전방 +Z, 위 +Y를 기준으로 맞춘다.
- 권총·단검의 기존 원점은 RightHand 본 머리 기준 (0.0475, 0.0684, -0.0285)m이다. [라이플·카타나 모션 v1](../../Player/Player_WeaponMotion_v1.md)은 양손 자세에 맞춘 (0.030, 0.084, -0.021)m와 장비별 회전을 쓴다. 배율 1을 유지한다.
- 끝점은 시각 효과 위치다. 라이플의 방향은 Grip의 전방을 쓴다. 카타나는 Grip에서 Blade로 향한다. 두 소품의 장착 자세는 별도 모션 원본에서 확인했다. Unity에서 축 변환과 끝점 방향을 다시 확인한다.

## 카타나 칼집

- [칼집 Blender 원본](Katana_Sheath_v1.blend)과 [FBX](Katana_Sheath_v1.fbx)는 기존 Katana_Test_v1과 함께 쓴다. 8개 메시, 840삼각형, 5개 재질이다.
- 원점 `Katana_Sheath`는 입구 중앙, 길이 방향은 Blender -Y다. 왼손 지점 `Katana_SheathHand`는 로컬 (0, -0.105, 0.001)m다. 수납한 `Katana_Grip`은 칼집 로컬 (0, 0.124, 0)m에 같은 회전으로 놓인다.
- [카타나 v4의 새 장착값](../../Player/Player_Katana_v4.md#v4-장착값)으로 검은 오른손, 칼집은 왼손에 배율 1로 붙인다. v2·v3와 위치와 회전이 다르다. Unity 교체 미리보기와 F6 플레이어에서 확인했다.
