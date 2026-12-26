# 영원한 가동 · 불타는 폐공장

[원화 비교판](index.html)에서 1·2키로 방을 바꾸고 3키로 나란히 본다. 아래 ‘참고 구도’를 누르면 설비와 가열로 전경을 볼 수 있다. 네 장 모두 1672×941 PNG다.

**정한 방향**　조립·프레스·금속 가열과 주조가 함께 있는 복합 산업공장이다. 초입은 섬뜩하고 보스방에 가까워질수록 웅장해진다.

| 장면 | 45도 쿼터뷰 시안 | 참고 구도 |
| --- | --- | --- |
| 초입 | [빈 조립 라인](01-assembly.png) | [프레스와 작업복](01-assembly-detail.png) |
| 보스방 | [중앙 가열로](02-furnace.png) | [가열로 전경](02-furnace-wide.png) |

- **초입**　주인 없는 작업복과 노란 안전모 옆에서 빈 벨트가 계속 돈다. 차가운 작업장에 환풍기 그림자가 드리우고 화재는 난간 건너편에서 먼저 보인다.
- **보스방**　컨베이어 대신 가열로로 이어지는 거대한 롤러가 보인다. 주인공의 크기를 비슷하게 유지하고 층층이 쌓인 통로와 쇳물 운반 용기로 높이를 드러냈다. 첫 전경보다 시점을 높여 바닥의 원형 레일 전체가 보이게 했다.
- **두 방을 잇는 단서**　초록 가동등과 닳은 황색 안전선, 칠이 벗겨진 청색 설비가 반복된다. 뜨거운 주황빛은 가장자리에 두고, 싸울 공간에는 차가운 청회색이 남는다.

## 적용 범위

[0A](../../ROADMAP.md#폐공장-개발-순서)의 환경 원화 초안이다. 45도 쿼터뷰를 목표로 그린 그림이며 Unity 카메라 각도나 이동 가능 범위를 측정한 자료는 아니다. 주인공은 크기를 비교하기 위해 넣었다. 무기 형태·보스 외형·방 배치·설비의 실제 동작과 피해는 이 그림으로 확정하지 않는다.

다음 화풍 비교에서는 같은 구도와 인물 크기로 ③과 ③+⑦을 대조한다. 초입의 어두운 철판 위에 코트가 묻히는지, 보스방의 쇳물과 적의 공격 예고가 구분되는지 살핀다.

## 생성 기록

2026-12-27. 내장 ImageGen으로 생성했다. 아래는 제작 순서대로 사용한 참조 자료와 요청 원문이다.

### 1. 초입 설비 참고

- 입력 1　[튜토리얼 전투 원화](../TutorialStyles-v1/01-semi-real.png)의 구도
- 입력 2　[주인공 롱코트 원화](../주인공/Player-Longcoat-v2.png)의 인물과 의상
- [결과 이미지](01-assembly-detail.png)

<details>
<summary>생성 요청 원문</summary>

```text
Use case: stylized-concept. Edit the first AbyssWalker environment keyframe into the eerie entrance to a BURNING ABANDONED INDUSTRIAL COMPLEX, "Perpetual Operation". Produce a single premium full-bleed widescreen 16:9 landscape environment illustration, high detail at 2048 × 1152 if possible. Image 1 is the game composition plate. Preserve its high three-quarter gameplay view pitched down approximately 45 degrees, floor diagonals, framing and relative scale of the playable figure. Completely replace the ruined temple setting, stonework, pillars and all creatures and projectiles. Image 2 is the identity and costume reference for the one small protagonist only. Never draw a character sheet. This is an original Korean dark action roguelite, a playable space with the evocative quality of a finished, hand-painted artbook illustration.

It is the first room, after the fire. Everyone has gone, yet the empty factory is clocking in for another shift. Strong, eerie quiet. Viewed from directly over a mezzanine floor, no horizon, no skyline, no eye-level aisle. Fill the canvas past the frame on every side. The factory's right-angled floor grid runs diagonally like the first image. The open playable floor fills most of the center of frame. It is a broad blunt-edged industrial concrete and blue-grey plate steel work bay with bolted inset hatch panels, drainage seams and a few old ochre walkway markings. The center is relatively smooth, readable, mostly clear, distinct from the cluttered machinery on the edges. Direct the eye in a Z from the small figure towards the abandoned production line and a burning bay beyond it.

Build a believable combination stamping and assembly works with an uncanny sense of depth. A wide empty slatted steel conveyor, clearly legible linked plates with teeth, rollers, interrupted yellow safety edges and tiny emerald RUN lamps, cuts diagonally across the rear of the floor and makes a right-angle return down one side, flush enough to walk across. At upper left, a large worn C-frame stamping press in chipped desaturated Prussian-blue paint, exposed compression piston, battered yellow-black striped die, and a single folded ochre industrial robot arm waiting over a bare belt. Its heavy industrial silhouette partially crops into the frame. A single abandoned yellow hardhat on the belt near the press, a worker's dark jacket draped over a low rail, a few scorched lockers at the edge. A short lit landing at the far side. Some broken clerestory window light, NOT a vista. Along the opposite railing and bottom right the steel grating opens onto an impossibly deep drop through receding levels of identical empty production lines, I-beams and hot pipes in cool blue-grey haze. Visibly burning localized ORANGE FLAMES curl up from a charred, partially collapsed industrial bay at the upper right; scattered embers from a second fire far below glow through gratings. No mistaking the fire, yet the dominant room is cool, not a lava level. Soot fans above the burning machinery. Only a couple of cropped chains in a near corner. No objects obstructing the player.

One lone full-body protagonist, just left of center on the open floor a little below center, only about 11–13% of image height, three-quarter back turned towards the far belt. Match the middle-aged man with swept dark hair streaked grey, black calf length split coat, red lining and red diagonal stitches high across his back from reference 2. A compact dark rifle in both hands at low ready, single sheathed sword at his hip, no gunfire. Cool ash light on the floor behind him clearly separates his dark silhouette; long grounded shadow, faint amber rim. Nobody else. No workers, corpses, enemies or boss.

Picture design: one diagonal shaft of pale, dusty, cold work light through a damaged roof illuminates the faded deck, with a broken fan-blade shadow and a thin slick of oil picking up an amber reflection. Charred blacks with shape, cool steel and petrol-blue midtones, small safety-yellow accents and only a few tiny green lamps, rust and burnt umber. Painterly semi-realism with subtle crisp ink accents, big designed shadow shapes, very specific distressed metal edges, chipped enamel, dry chalky concrete, light caught in smoke. Layered silhouettes, quiet center and rich handcrafted edges at game scale. Emphasize a real fire-damaged human workplace still operating, unsettling and powerful, industrial rather than mystical. No text, no legible letters/numbers, no logos, no HUD, no panels, no frame, no split views, no diagrams, no excessive cables, no futuristic neon, no floating island or miniature diorama, no fantasy masonry, no uniform orange grading.
```

</details>

### 2. 보스방 전경 참고

- 입력 1　[초입 설비 참고](01-assembly-detail.png)의 재질·빛·주인공
- [결과 이미지](02-furnace-wide.png)

<details>
<summary>생성 요청 원문</summary>

```text
Use case: stylized-concept. Image 1 is the established AbyssWalker entrance key art. Transform the entrance into a DIFFERENT, monumental final battle chamber deep inside this very same haunted multi-industry factory. Retain the lone player's design, industrial design language, chipped blue enamel and yellow paint, characteristic little green machine lamps, dark semi-realistic painted art direction and high 3/4 game camera. Replace the entire layout and all the machinery. One single full-bleed premium 16:9 landscape environment concept frame, no collage. The moment before the factory director boss appears; the room itself is the subject. No boss or monsters yet.

Art direction: the quiet assembly line has opened onto a staggering abyss of industry. Anger, scale and terrible order, the operating heart of a factory that can never stop. Real industrial mass and weight, a fearless iconic silhouette, atmospheric painterly game illustration with designed shadow masses and crisp ink-like edges. A gigantic, soot-black steel reheating furnace with its huge rectangular upraised segmented blast shutter dominates the upper third, a blinding white-yellow horizontal aperture with hot orange billets on driven rollers disappearing into the bed. Enormous hydraulic cylinders on either side, thick curving oxidized cooling ducts, tensioned hoist chains and trussed overhead crane girders continuing beyond the frame. Dense bands of small maintenance catwalks lit by emerald status lamps, and narrow deserted control-room windows making it clear the structure towers many storeys above the hero. The opening, firebrick lining and orange-hot rollers are key, do not turn it into a round portal, throne or face. On one flank, a huge suspended tilting steel foundry ladle pouring a beautiful single white-gold stream of molten steel into a receiving channel DEEP IN THE TRENCH off the playable area; sparks and reflected light rising from that drop. On the opposite flank the outer structure has caught fire, rising wind-torn flames, broken girder silhouettes and suspended haze reveal further levels of gantries deep below. Keep the silhouette of the ladle and chains physically legible, properly attached. No ceiling or sky. The molten metal must not obscure playable space.

Camera and scale are crucial: steep bird's-eye quarter view looking DOWN 45 degrees, diagonally across a broad elevated chamfered rectangular forging deck, no horizon or low frontal vista. Keep straight columns vertical. Back the camera off just enough for the hero to be SMALL, full body 8–10% of the height; this is a playable game world, not a film poster. Center and lower half: a generous, continuous open boss arena made of subdued cool blue iron plates with seams, bolts, worn stencil-yellow safety edging and embedded grate strips, open on all sides to the furnace trenches. A wide flush turntable set into the floor with concentric steel tracks and a few mechanical latches suggests its industrial purpose, no central pedestal, no fences across the fighting area. A short entry bridge connects at the lower left; small repeats of the first room's chevrons and green lamps run up the two sides. A few black foreground chains frame an outer corner only. Hot rim light grazes edges of the uncluttered deck, cool graphite-blue shadows remain distinct and dominant on its surface. A wedge of cold overhead light catches drifting ash over the player's position and defines his silhouette. Little sparks in the air, cut-out depth with row after row of pipes fading to blue. Naturalistic exposure, no global orange wash.

Just one small protagonist slightly below center facing the furnace in a 3/4 rear view. Preserve the first picture's windswept dark hair, long black split-tailed coat with thin diagonal red stitches and muted red lining. Grey rim-lit upper outline, well-grounded boots and long shadow towards camera. He holds a dark compact carbine in both hands at low ready. Grand and ominous, a forceful step up from the first image. Do NOT draw the entrance room again: no familiar small press, robot arm, lockers or hardhat. Avoid fantasy ornaments, magic symbols, visible monster, demons, giant faces, text or numbers, graphic overlays, frame, HUD, logos. No cutaway diorama or perspective toward the horizon.
```

</details>

### 3. 보스방 쿼터뷰

- 입력 1　튜토리얼 A방의 기존 Unity 캡처 `D:\AW_Temp\DarkComic_20261226\Preview\00.png`의 시점
- 입력 2　[보스방 전경](02-furnace-wide.png)의 가열로와 설비
- [결과 이미지](02-furnace.png)

<details>
<summary>생성 요청 원문</summary>

```text
Use case: stylized-concept. EDIT IMAGE 1, the steep top-down oblique action RPG screenshot. Keep its exact steep 3/4 overhead gameplay camera, diagonal rectangular floor perspective and head-to-toe player scale. Treat Image 2 exclusively as MATERIALS / INDUSTRIAL DESIGN and ART STYLE reference for reskinning image 1 as a gigantic infernal steelworks boss arena. Do not use the camera angle or straight-on composition of image 2. Only ONE beautiful edge-to-edge widescreen landscape 16:9 illustrated game screenshot. No text, no UI of any kind.

PRIMARY CHANGE: Everything should be seen diagonally from far ABOVE with the camera pointing 45 degrees DOWN. The viewer is on a crane above the small figure, seeing TOPS of the player, the tilted ladle and furnaces. Tall industrial structure extends beyond the upper and right frame. The floor should sweep from lower-left towards upper-right like image 1. Vertical uprights stay vertical. Compose around the ENTIRE circular industrial turntable in the center of a wide elevated diamond-shaped arena: its two round embedded steel floor rails must appear as a tall near-round ellipse (HEIGHT 70 percent of its width), occupying about 2/3 of image height. The player is just under center inside this oval. Cool desaturated blue-black plates of the large FLAT unbroken fighting surface, perspective-matched recessed hatches, sparse well-designed details, brushed metal, soot, slotted drain grates, bold diagonal shadows and warm reflections. This floor is the main subject, not the distant scenery. A chamfered deck with chipped yellow lines and little green status lamps on the edges. Two short bridges connect it to the surrounding works over deep glowing chasms. A small solitary full body copy of the long dark-haired streaked-black hero from image 2, dark split calf-length coat, muted red lining, diagonal red stitches, compact rifle at low ready in both hands. Strong rim on his small dark silhouette. Head-to-toe height only one ninth of canvas, not a portrait.

Around this industrial arena, carry over image 2's exact design details from a MUCH HIGHER, rotationally offset vantage point: the enormous rectangular slab-reheating furnace is now SEEN OBLIQUELY and CROPPED HARD by upper RIGHT edge, its roller bed angled down-left, its heavy striped guillotine door with one immense hydraulic piston, blazing white-orange steel bars on rollers. Top left: look DOWN INTO a massive foundry ladle with a glowing molten interior suspended from a stout yoke and chain, pouring a gold stream over the edge into the receiving trench far below. Steel grates, yellow handrails, catwalks, thick run of bent pipes and devastating orange industrial fires falling away into smoky grey-blue vertical shafts at the edges. Huge scale through LAYERED levels far BELOW the arena floor. Hot perimeter, cool open deck. A few near black chains frame an outer corner. Close, immersive, beautiful high-end semi-realistic painted action game environment with crisp ink accents, readable large shapes, selective sharp chipped enamel details. Increasingly grand and oppressive. No horizon, no far walls seen frontally. No monsters or boss yet. Remove ALL original creatures, red attack marks, HUD and masonry of image 1. No letters or numerals, overlays, crosshair, borders, collage, pillars on the platform, fantasy or magical sigils. Return only the finished full-resolution illustration.
```

</details>

### 4. 초입 쿼터뷰

- 입력 1　[보스방 쿼터뷰](02-furnace.png)의 인물 크기와 카메라 구도
- 입력 2　[초입 설비 참고](01-assembly-detail.png)의 장소와 조명
- [결과 이미지](01-assembly.png)

<details>
<summary>생성 요청 원문</summary>

```text
Use case: stylized-concept. Create a matching game camera keyframe for the eerie beginning of this same factory dungeon. Edit IMAGE 1 retaining its exact HIGH camera angle (looking DOWN 45° with the ground planes receding at a diagonal, seeing the TOPS of equipment), its scale, lone full-body in-game hero just off center (approximately 10% of the picture height) and the highly finished painted illustration quality. Transform all the architecture into the much colder, lonelier, abandoned assembly bay from IMAGE 2. Image 2 is the EXACT design and lighting reference for the room, props, industrial press, empty belt, yellow helmet and broken clerestory shadows. Re-imagine the room from higher up: if the viewer is playing the same game in both pictures, the camera has traveled from the arena back to the entrance, retaining its overhead pitch. Single full bleed 16:9 landscape image. The first image supplies viewpoint ONLY. Remove the circular disk, the round rail, octagonal island outline, ladle, blast door, furnace and metal waterfalls completely. This is the eerie assembly line BEFORE the foundry.

The drama is an abandoned place that is impossibly still in operation. The middle storey of a multilevel industrial complex. Wear and soot but quiet and restrained. Vast diagonal, rectangular continuous factory floor extending outside the crop, blue-grey beaten concrete and some inset steel access plates; plenty of clear floor around the dark protagonist. The top faces of all machinery and decking are very visible. Two wide empty recessed slat conveyors with realistic crosswise steel treads and a well-spaced row of tiny green run lights. Most importantly one belt is flush with the floor and crosses the playable area diagonally from the MID LEFT to the LOWER RIGHT foreground, passing a little below the hero's feet, so a player could walk on it. No fence, no tall side walls on this one. Another runs through the press at the rear. Short worn yellow boundary lines and old grating drainage slots. Do not use a road. The worn, chipped Prussian blue hydraulic press with its yellow-black striped upper die from image 2 and a single forgotten yellow hardhat waiting on the moving conveyor anchor the upper left. Press base visible, easy to recognize. Ochre assembly robot slumped at a work station, scorched locker and abandoned charcoal jacket on a rail. A short staircase leading out upper center. At upper right there is ONE dramatic bank of ORANGE FLAMES raging inside a wrecked assembly line beyond the railing, backlights twisted steel, real trailing dark smoke, fire reflecting in a thin oil spill. On the right, open grating with a very deep VERTICAL view of the factory many floors beneath: soot-black steel truss shadows, repeated dark conveyors and little eerie green lamps on the lower levels descending into cold blue haze. Scarcely lit pipes at the edge. Empty, haunting; show human absence. A striking, crisp industrial exhaust fan's broken spoke-like shadow thrown diagonally from the unseen roof across one part of the floor, shafts of pale dusty light and a patch of silvery blue illumination behind the small hero. Preserve dark, icy steel and slate blue tones over most of the frame, no excessive orange. Painterly textured edges, confident graphic lighting, subtle linework and broad, expertly composed shadows, realism of wear, clear silhouettes. High-end original game environment art.

Keep just the single man in the black long coat with red lining and a small red diagonal stitched seam across his back; dark hair with grey streaks, compact rifle, looking towards the press, feet planted and casting a long shadow. No other humans, enemies, robots shaped like people, text or letters, logo, interface, bars, frame, callouts, watermarks, no isometric toy cutaway, no collage. Do not lower the camera: the floor should look deep and extend across the frame like a true overhead action RPG.
```

</details>
