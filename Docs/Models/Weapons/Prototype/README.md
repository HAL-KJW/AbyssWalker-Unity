# 전투 테스트용 임시 소품

각 .blend에서 부위별 메시와 재질을 수정한다. 같은 이름의 .fbx는 Unity 연동용이다. 정식 디자인과 Unity 적용은 미정이다.

| 파일명 | 손잡이 루트 | 끝점 | Blender 로컬 좌표(m) | 삼각형 |
|---|---|---|---|---|
| Rifle_Test_v1 | Rifle_Grip | Rifle_Muzzle | (0, -0.760, 0.112) | 648 |
| Katana_Test_v1 | Katana_Grip | Katana_Blade | (0, -1.078, 0.0924) | 762 |

- 원점은 손잡이 중심, 스케일 1, Blender 전방 -Y, 위 +Z. FBX 내보내기는 -Z Forward, Y Up. Unity에서는 전방 +Z, 위 +Y를 기준으로 맞춘다.
- 권총·단검의 기존 원점은 RightHand 본 머리 기준 (0.0475, 0.0684, -0.0285)m이다. [라이플·카타나 모션 v1](../../Player/Player_WeaponMotion_v1.md)은 양손 자세에 맞춘 (0.030, 0.084, -0.021)m와 장비별 회전을 쓴다. 배율 1을 유지한다.
- 끝점은 시각 효과 위치다. 라이플의 방향은 Grip의 전방을 쓴다. 카타나는 Grip에서 Blade로 향한다. 두 소품의 장착 자세는 별도 모션 원본에서 확인했다. Unity에서 축 변환과 끝점 방향을 다시 확인한다.
