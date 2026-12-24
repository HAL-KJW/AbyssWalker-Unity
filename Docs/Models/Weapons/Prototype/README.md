# 전투 테스트용 임시 소품

각 .blend에서 부위별 메시와 재질을 수정한다. 같은 이름의 .fbx는 Unity 연동용이다. 정식 디자인과 Unity 적용은 미정이다.

| 파일명 | 손잡이 루트 | 끝점 | Blender 로컬 좌표(m) | 삼각형 |
|---|---|---|---|---|
| Rifle_Test_v1 | Rifle_Grip | Rifle_Muzzle | (0, -0.760, 0.112) | 648 |
| Katana_Test_v1 | Katana_Grip | Katana_Blade | (0, -1.078, 0.0924) | 762 |

- 원점은 손잡이 중심, 스케일 1, Blender 전방 -Y, 위 +Z. FBX 내보내기는 -Z Forward, Y Up. Unity에서는 전방 +Z, 위 +Y를 기준으로 맞춘다.
- Player_Motion_v2.blend의 권총·단검 공통 원점은 RightHand 본 머리 기준 로컬 (0.0475, 0.0684, -0.0285)m이다. 기존 장비 원점에 Grip을 맞춘다. 기존 메시의 1.95배는 다시 적용하지 않는다.
- 끝점은 시각 효과 위치다. 라이플의 방향은 Grip의 전방을 쓴다. 카타나는 Grip에서 Blade로 향한다. 기존 단검은 역수라 장착 회전과 손 자세는 별도 확인한다.
