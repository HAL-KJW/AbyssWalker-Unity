# 튜토리얼 보스 등 계단 받침

[편집본](Enemy_TutorialBoss_ArchSupport_v1.blend)은 [Claude Motion v1](../Claude/README.md)의 사본이다. 원화의 넓은 돌 견갑과 어두운 파단면을 따라 양쪽 첫 단 아래에 돌을 덧댔다. 등 중앙으로 얇게 이어지며 아치 안쪽과 작은 균열은 열어 뒀다. 첫 시안은 계단 낙하 뒤 끝이 뿔처럼 보여 폭과 깊이를 줄였다.

## 편집과 재내보내기

- Blender 5.3.1에서 `TutorialBoss_Skin` 편집 모드로 들어가 받침 위에서 L로 한쪽씩 선택한다. 정점 번호는 39648부터 시작한다. 두 조각은 각각 닫힌 메시이며 기존 석재 UV 영역과 재질 한 개를 공유한다. 새 정점 180개는 Chest 100%다. 기존 59,614삼각형에 352개를 더했다.
- [build_support.py](build_support.py)의 LEFT, RIGHT는 정면에서 본 모서리 위치다. 모양을 다시 생성할 때만 원본 Motion v1을 입력으로 쓴다. 리그 생성이나 모션 굽기는 필요 없다.
- 사본은 원본의 20fps 연결 미리보기를 유지한다. [export_candidate.py](export_candidate.py)는 별도 Blender 프로세스에서 미리보기를 제외하고 60fps로 FBX만 저장한다. 아래 명령은 프로젝트 루트에서 실행하며 기존 출력 파일은 덮어쓰지 않는다.

```powershell
$boss = 'Docs/Models/Enemies/튜토리얼보스'
$work = "$boss/ArchSupport"
$blender = 'D:/Blender/blender.exe'
$copy = "$work/Enemy_TutorialBoss_ArchSupport_v1.blend"
$out = 'D:/AW_Temp/BossArch_20261218'
# 편집본 그대로 내보내기
& $blender -b $copy --python-exit-code 1 -P "$work/export_candidate.py" -- "$out/reexport.fbx"
# 외곽선을 수정해 새 사본을 만들 때만 실행
& $blender -b "$boss/Claude/Enemy_TutorialBoss_Claude_Motion_v1.blend" --python-exit-code 1 -P "$work/build_support.py" -- "$out/rebuild.blend"
```

## 확인 결과와 Unity 인계

- 후보는 `D:\AW_Temp\BossArch_20261218\Enemy_TutorialBoss.fbx`다. SHA-256은 `C5D0099D7AB2DD6CA68CD353BB0A7386BAEF8D04CA85EF2DCD9D72E7F005CEEB`다. 같은 폴더에 비교표와 로그를 뒀다.
- `Compare.jpg`의 왼쪽은 원본, 오른쪽은 편집본이다. 720×380 정면 렌더에서 배경에 해당하는 밝은 픽셀(R > 155)을 셌다. 좌상단 기준 [515,562)×[205,267)에서 1,034 → 94, [351,414)×[238,282)에서 771 → 0, 중앙 아치 [312,431)×[112,175)에서 6,224 → 6,224다. 다른 각도에서는 일부 틈이 보인다.
- `Motion.jpg`, `Detail.jpg`, `Enrage.webp`, `Death.webp`에 기존 동작을 기록했다. 45도와 정면·후면 주요 프레임을 확인했다. `local.log`의 18개 표본에서 받침의 Chest 추종 오차는 0.000001m 미만이다. 대기·포효·2페이즈 대기 때 두 돌이 계단 밑에 닿는다. 사망 54~72f에 미끄러지는 계단과 일부 겹치며 81·93·150f에는 양쪽 모두 분리된다. 전 동작의 관통 검사는 하지 않았다.
- `qa.log`와 `fbxqa.log` 기준 뼈 41개, 원래 정점 위치·가중치·면 인덱스·노멀·UV 유지. FBX 내부 ID와 기록 순서가 달라 클립·뼈·속성·축으로 대조했다. 60fps 32개 클립의 12,096개 곡선과 키 시간·값이 같다. 원본의 2K 이미지 3개는 편집본에 내장했다.
- Unity에 위 후보를 그대로 적용했다. FBX의 텍스처 절대 경로는 임시 폴더를 가리키므로 재적용 때도 기존 `.meta`(GUID `236861b8cceee084ea62015aedf6f548`, materialImportMode 0)와 외부 재질·텍스처를 유지한다. Unity의 41본·32클립 및 F8 검증은 [작업 이력](../../../../WORK_HISTORY.md)을 참고한다.

## 돌 틈의 기운 위치 참고

아래 표는 Blender 휴식 자세에서 구한 접점 후보(m)다. Unity는 보스 프리팹 루트의 `TutorialBossEmbers`에서 뼈별 로컬 위치를 쓴다. Body는 몸 안쪽, Arch는 분노 때 벌어진 등과 계단 안쪽, Vents는 틈 위로 올라오는 기운이다. Chest와 양쪽 Stair의 위치는 포효와 휩쓸기 예고에서 함께 확인한다. Blender 좌표를 그대로 복사하지 않는다.

| 정면 기준 | Blender 모델 XYZ | Blender Chest 로컬 XYZ |
|---|---|---|
| 왼쪽 접점 | −0.92, 0.03, 2.70 | −0.92, 0.7192, −0.0352 |
| 오른쪽 접점 | 0.99, 0.20, 2.79 | 0.99, 0.8032, −0.2083 |
| 등 중앙 | 0, 0.12, 2.63 | 0, 0.6461, −0.1227 |
