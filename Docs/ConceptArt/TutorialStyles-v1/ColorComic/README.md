# A방 다크 코믹스 붓결

[③의 먹선](../03-dark-comic.png)과 [⑦의 색](../07-ink-color.png)을 참고한 F1 비교용 시안이다. [바탕 붓결](InkWash.png)은 내장 ImageGen으로 제작했다. 아래에 생성 요청 원문을 남긴다.

## Unity 적용

- [A방 전용 텍스처와 재질](../../../../Assets/Art/Materials/RoomLooks/Comic)에서 바닥, 석조물 6종, 주인공과 일반 적 3종의 색을 관리한다. [DevRoomLooks](../../../../Assets/Data/Dev/DevRoomLooks.asset)의 **③+⑦ 다크 코믹스**에서 원래 UV에 맞는 텍스처를 연결한다.
- 원본 바닥의 판석과 기둥 밑 그늘을 유지한다. 밝은 면은 황금색, 어두운 면은 남색·보라색으로 칠했다. 돌 틈과 그늘에 빗금을 더하고, 캐릭터는 가면·코트 안감·균열의 색을 남긴다.
- Unity의 표면 굽기 자료와 적용 결과는 `D:\AW_Temp\ComicRoom_20261226\Bake`에 있다. `ColorComic.shader`와 `ColorComic.cs.txt`를 사용했다. 새 표면을 구울 때는 먼저 이 폴더에 출력하고 게임에서 비교한다.

## 붓결 생성 요청

```text
Generate one original square, flat, seamlessly repeating full-bleed 2D albedo texture for use on individual honed dark limestone slabs in a dark fantasy indie comic book game. It is a close-up of ONE uninterrupted open flat area of colored ink and gouache on the rock, seen perfectly straight down, no perspective and no stone boundaries. This is an artist's hand-painted material sample. Absolutely flat and evenly lit at every edge. Blue-violet opaline slate, deep ultramarine and muted indigo flint with irregular swaths of brighter lapis blue, muted periwinkle and violet glazed into each other. Rich but controlled saturation, mostly middle dark values around sRGB #414584 and #263462, some #63558c and #3465a1. Large quiet polygonal brush planes, distinct confident rectangular angled chisel marks, clear broken drybrush streaks in varied directions. Here and there, clusters of short tapered black India ink hatching, artistic calligraphic flicks and sparse thin pale turquoise edge scratches on mineral chips. Graphic dark adventure comic inking with painterly flat color, organic hand-made variations in scale, subtle coarse tooth, plenty of resting space. No tiles nor seams nor grout, no surface dividing lines, no giant cracks, no focal center, no bands of light, no highlights from a light source, no glow or shadows, no vignette or gradient, no characters, no writing, no border or text, no frame. One square tileable game texture from corner to corner.
```
