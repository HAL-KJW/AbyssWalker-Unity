# 튜토리얼 A방 순수 ③ 다크 코믹스

기준은 사용자가 고른 **F1 화풍 미리보기 → 3 다크 코믹스** 전투 화면이다. [초기 원화](../03-dark-comic.png)와 구분한다. 비교 캡처는 `D:\AW_Temp\ArtPreview_20261226\Preview\03.png`에 있다.

## 재질

- [흑백 잉크 원본](DryInk.png)은 내장 ImageGen으로 만들었다. 원래 판석의 경계와 그늘, 석조물과 캐릭터의 UV를 따라 검은 잉크, 회보라, 아이보리의 여섯 명암 단계로 다시 구웠다. ⑦의 색과 ③+⑦의 텍스처는 섞지 않았다.
- [전용 텍스처와 재질](../../../../Assets/Art/Materials/RoomLooks/DarkComic)에서 `Dark_Court_A`는 4096×4096, 주인공·망각자·사수형·돌격형은 각각 1024×1024다. 나머지 6장은 계단·기둥·문·석함 등에서 쓴다. 바닥 빗금은 돌 표면에 고정한다.
- [DevRoomLooks](../../../../Assets/Data/Dev/DevRoomLooks.asset)의 **순수 ③ 다크 코믹스**에서 원본과 시안의 연결을 관리한다. 주광·그림자는 그대로 두고 절벽과 안개, 문양은 재질 사본에서만 바꾼다.
- `Dark_Stone`의 Pattern은 빗금 농도, `Dark_Hero`와 `Dark_Character`의 Rim은 각각 주인공과 적의 윤곽 밝기다. `Dark_Lines`는 ③에서 쓰던 방식으로 화면 깊이 차이를 찾아 먹선과 밝은 선을 그린다. Palette·Wash를 0으로 두고 Width로 선 두께를 조절한다. 복사한 재질을 다시 보려면 원본을 거쳐 시안을 고른다.
- `Dark_Warning`과 `Dark_Swing`의 Width는 경계선 두께, Fill은 안쪽 농도다. 공격의 크기와 표시 시간은 원래 메시와 알파를 따른다. 탄환과 궤적, 카타나 검기는 Effects에 따로 연결한다.
- `D:\AW_Temp\DarkComic_20261226\Bake`에 `DarkComic.shader`, `DarkComic.cs.txt`와 출력 파일을 뒀다. 원본 텍스처와 새 잉크를 Unity에서 읽어 같은 UV에 맞춰 구운 뒤 결과를 기존 GUID에 맞춰 교체한다.

## 잉크 생성 요청

```text
Create one square seamless grayscale printmaking material sample for the surfaces of a top down 3D dark graphic novel game. Pure black charcoal India ink and unprinted paper only, an artisan pen-and-ink stipple and dry-brush transfer sheet. A perfectly flat, evenly inked, medium-value worn limestone texture for UV mapping, seen straight down with NO perspective and NO lights. The entire square is ONE continuous uninterrupted rock surface made of graphic, blunt, irregular patches of dry ink scumbling, broken fields of pale scratched ink, small islands of dense etched parallel fine diagonal hairline hatching in the dark pockets, open quiet areas, some flecked dry black deposits and porous screen printing grain. Subtle larger clusters and energetic smaller gouges, a painterly distribution of hand drawn textural marks. Mostly middle grey and pale grey, occasional black areas. Variation evenly balanced across the field, monochrome. This is a material texture asset only. No cracks that cut across the image, no stones or tile borders, no panels, no illustration scenery, no props or people, no centered shapes, no directional beams or highlights, no lighting, no edge darkening, no frame, absolutely no text. Full bleed right to the four sides.
```
