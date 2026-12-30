// 도감에 보이는 순서다. 첫 그림이 표지이며 나머지는 같은 항목에서 넘겨 본다.
const player = '주인공/C안_v1/';
const old = '주인공/';
const tutorial = 'Tutorial-Tripo-Codex-v1/';
const styles = 'TutorialStyles-v1/';
const concepts = 'Factory-v1/';
const gallery = [];
function work(id, group, state, title, note, views, links = [], fit = 'cover') {
  gallery.push({ id, group, state, title, note, views, links, fit });
}

const archive = 'file:///D:/AbyssWalker_Archive/';
const rigC = archive + '02_주인공/07_Blender원본/C안_전용리깅과동작검증_v4/';
const prepC = archive + '02_주인공/07_Blender원본/C안_게임용정리와뼈대검사_v3/';
const mendC = archive + '02_주인공/07_Blender원본/C안_심리스2K_직접봉합과안감_v2/';
const hoodC = archive + '02_주인공/07_Blender원본/C안_심리스2K_후드와수선_v1/';
const tripoC = archive + '02_주인공/06_Tripo원본/C안_전신모델_v1/텍스처비교_v1/';
const corrected = archive + '02_주인공/07_Blender원본/C안_전신보정_v1/';
const reference = [['원화와 보정 전후 비교 · D 드라이브', corrected + 'index.html'], ['Blender 보정본 v1 · D 드라이브', corrected + 'Player_C_Adjusted_v1.blend'], ['주인공 제작 기준', player + 'README.md'], ['전투와 원화 기획', '../PROJECT_HANDOFF.md']];
const models = '../Models/';
const art = '../../Assets/Art/Models/';
const current = [['기존 플레이어 FBX', art + 'Player/Player.fbx'], ['기존 모션 원본', models + 'Player/Player_Motion_v2.blend']];
const map = [['맵 원본', models + 'Environment/TutorialMap/Codex/TutorialMap_Codex_v2.blend'], ['환경 FBX', art + 'Environment/OblivionV2/OblivionV2.fbx']];
const enemies = [
  ['forgotten', '망각자', '망각자/', 'Enemy_Melee', 'Enemy_Melee_Motion_v2.blend'],
  ['ranged', '사수형', tutorial + '01-사수형/', 'Enemy_Ranged', 'Enemy_Ranged_Motion_v1.blend'],
  ['charger', '돌격형', tutorial + '02-돌격형/', 'Enemy_Charger', 'Enemy_Charger_Motion_v3.blend'],
  ['arch', '튜토리얼보스', tutorial + '03-튜토리얼보스/', 'Enemy_TutorialBoss', 'ArchSupport/Enemy_TutorialBoss_ArchSupport_v1.blend']
];
function four(folder, prefix = true) {
  return ['Front', 'Left', 'Right', 'Back'].map((face, i) => [
    ['정면', '인물 왼쪽', '인물 오른쪽', '후면'][i],
    folder + (prefix ? '0' + (i + 1) + '-' : '') + face + '.png'
  ]);
}

work('father', '주인공', '확정', '주인공 C안', '얼굴을 감춘 검은 후드와 왼쪽 어깨의 수선. 코트 안쪽에만 짙은 버건디가 드러납니다. 심리스 2K v2가 확정 외형입니다. v4 리그와 3+ 캐릭터·전투가 주인공 기준입니다. 기존 라이플과 카타나를 든 손과 코트의 움직임을 영상에서 확인할 수 있습니다.',
  [['후방', player + '기준원화/왼쪽_어깨_수선B_후방.png'], ['정면', player + '기준원화/왼쪽_어깨_수선B_정면.png']],
  [['확정 3+ · 이동과 회피 영상 및 실측 · D 드라이브', archive + '09_영상과검증/주인공_C안_이동과회피_v4/index.html'],
   ['3+ 직접 조작 씬', '../../Assets/PlayerC/FatherMovement.unity'],
   ['Unity v4 · 주인공 화풍별 영상과 성능 · D 드라이브', archive + '09_영상과검증/주인공_C안_Unity_v4/index.html'],
   ['Unity v4 · 독립 프리팹', '../../Assets/PlayerC/Father.prefab'],
   ['Unity v4 · 재생 씬', '../../Assets/PlayerC/FatherPreview.unity'],
   ['v4 손과 코트 영상 · 정상과 느린 재생 · D 드라이브', rigC + 'index.html'],
   ['v4 기존 4동작 재생용 Blender · D 드라이브', rigC + 'Player_C_MotionPreview_v4.blend'],
   ['v4 기본 자세 전용 리그 · D 드라이브', rigC + 'Player_C_Rig_v4.blend'],
   ['v3 게임용 사본과 기존 뼈대 비교 · D 드라이브', prepC + 'index.html'],
   ['v3 게임용 Blender 사본 · 리깅 전 · D 드라이브', prepC + 'Player_C_Seamless2K_PreRig_v3.blend'],
   ['모션 152개 활용 권장표 · D 드라이브', prepC + '모션별_판단_152개.csv'],
   ['v2 왼쪽 어깨와 버건디 안감 전후 비교 · D 드라이브', mendC + 'index.html'],
   ['v2 심리스 2K Blender 보정본 · D 드라이브', mendC + 'Player_C_Seamless2K_MendLining_v2.blend'],
   ['v1 후드와 수선 전후 비교 · D 드라이브', hoodC + 'index.html'],
   ['v1 심리스 2K Blender 보정본 · D 드라이브', hoodC + 'Player_C_Seamless2K_HoodStitch_v1.blend'],
   ['Tripo 텍스처 3종 비교 · D 드라이브', tripoC + '비교판/index.html'],
   ['주원 원본 4K ZIP · D 드라이브', tripoC + 'Player_C_Tripo_Textured_v1.zip'],
   ['자동 리그 달리기 영상 · D 드라이브', tripoC + '비교판/rig.mp4'], ...reference], 'portrait');
work('turnaround', '주인공', '제작 자료', 'Tripo 4면도', '빈손 A자세의 제작용 원화입니다. Tripo에는 정면·인물 왼쪽·인물 오른쪽·후면을 각각 넣습니다.',
  [['전체 비교', player + '비교판/주인공_C안_4면도.png'], ...four(player + 'Tripo_4면도/', false), ['세부 대조', player + '비교판/후드_수선_손_안감_부츠.png']],
  [['입력용 네 장', player + 'Tripo_4면도/'], ...reference], 'sheet');
work('return', '주인공', '참고', '전투와 귀환', '여섯 상황을 담은 일곱 장면. 이중 각성은 심연과 폐공장 두 곳에서 비교합니다. 106px 판의 오른쪽 아래 한 칸은 기존 Unity 화면입니다.',
  [['7장면', player + '상황별원화/전투와_귀환_7장면.png'], ['게임 배율 106px', player + '상황별원화/게임_배율_106px.png']],
  [...reference, ['개별 장면 · D 드라이브', archive + '02_주인공/05_상황별원화/전투와_귀환_C안_v1/index.html'],
   ['각성 8종 · D 드라이브', archive + '02_주인공/04_각성디자인/각성_8종_v1/index.html']], 'plate');
work('factory', '환경', '후보', '영원한 가동', '불타는 폐공장의 조립 구역과 가열로. 배치와 정식 화풍을 정하기 위한 후보입니다.',
  [['조립 구역', concepts + '01-assembly.png'], ['설비 확대', concepts + '01-assembly-detail.png'], ['보스방', concepts + '02-furnace.png'], ['가열로 전경', concepts + '02-furnace-wide.png']],
  [['구도 비교', concepts + 'index.html'], ['환경 기획', concepts + 'README.md'], ['스토리', '../STORY_DESIGN.md']]);
work('oblivion', '환경', '제작 자료', '망각의 심연', '정식 튜토리얼의 바닥과 기둥, 절벽을 잡을 때 쓴 배경 원화입니다.',
  [['맵 v2', 'TutorialMap-v2.png'], ['이전 맵 v1', 'TutorialMap-v1.png']], map);
work('enemy', '몬스터', '참고', '심연의 적들', '튜토리얼에 등장하는 적의 체형과 전투 역할을 비교합니다.',
  [['적 구성', 'TutorialEnemies-v1.png'], ['근접형 초기 원화', 'TutorialMelee-Model-v1.png']], [['전투 기획', '../GAME_DESIGN.md']]);
work('boss', '보스', '참고', '계단을 짊어진 보스', '양쪽 돌 받침과 등 위의 계단 아치가 특징입니다. 아래 자료에서 실제 제작본을 확인할 수 있습니다.',
  [['보스 원화', 'TutorialBoss-v1.png']], [['돌 받침 제작 기록', models + 'Enemies/튜토리얼보스/ArchSupport/README.md'], ['보스 FBX', art + 'Enemies/튜토리얼보스/Enemy_TutorialBoss.fbx']]);
work('style', '화풍', '후보', '튜토리얼 화풍 7종', '같은 방에서 명암과 색, 먹선의 강도를 비교한 원화입니다. 게임 전체 화풍은 미정입니다.',
  [['③ 다크 코믹스',styles+'03-dark-comic.png'],['전체 비교',styles+'compare.png'],['① 반실사',styles+'01-semi-real.png'],['② 셀',styles+'02-cel.png'],['④ 유화',styles+'04-oil.png'],['⑤ 채색',styles+'05-ink-paint.png'],['⑥ 수묵',styles+'06-ink-wash.png'],['⑦ 먹선과 색채',styles+'07-ink-color.png']],
  [['화풍 비교판',styles+'index.html'], ['실기 비교 · D 드라이브',archive+'05_환경과던전/튜토리얼_화풍/다크코믹스_전투_보강/index.html']]);
for (const [id, name, dir, mesh, source] of enemies) {
  const display = id === 'arch' ? '튜토리얼 보스' : name;
  work(id, id === 'arch' ? '보스' : '몬스터', '제작 자료', display + ' 4면도', display + '의 외형을 정리한 제작용 그림입니다. 실제 모델은 연결된 파일에서 확인하세요.',
    [['전체 비교',dir+'00-Turnaround'+(id === 'forgotten'?'-v1':'')+'.png'], ...four(dir)],
    [['제작 기록',(id === 'forgotten'?dir:tutorial)+'README.md'],['Blender 원본',models+'Enemies/'+name+'/'+source],['Unity FBX',art+'Enemies/'+name+'/'+mesh+'.fbx']], 'sheet');
}
work('pillar', '환경', '후보', '심연의 기둥', '높이 3.5m로 비교하는 기둥의 기준 원화입니다. 최종 채택본은 미정입니다.',
  [['기둥 원화', 'TutorialPillar-v1.png']], [['기둥 원본',models+'Environment/TutorialPillar/Codex/TutorialPillar_Codex_v1.blend'],...map], 'plate');
work('inks','화풍','참고','먹선과 표면','③과 ③+⑦의 재질에 사용한 마른 먹과 번짐의 차이입니다.',
  [['마른 먹',styles+'DarkComic/DryInk.png'],['먹 번짐',styles+'ColorComic/InkWash.png']],
  [['③ 재질',styles+'DarkComic/README.md'],['③+⑦ 재질',styles+'ColorComic/README.md']]);
work('past-player','주인공','이전 안','이전 주인공 탐색','실루엣과 롱코트, 표정과 화풍을 비교한 기존 자료입니다. 현재 주인공은 C안입니다.',
  [['실루엣',old+'Player-Silhouettes-v1.png'],['디자인',old+'Player-Designs-v1.png'],['표정',old+'Player-Expressions-v1.png'],['롱코트',old+'Player-Longcoat-v2.png'],['쿼터뷰',old+'Player-QuarterView-03-05-v1.png'],['화풍',old+'Player-Style-ABC-v1.png']],current,'plate');
work('old-a','주인공','이전 안','기존 주인공 A안','초기 Tripo 검토 자료입니다. 신규 C안과 구분해 보관합니다.',
  [['전체 비교',old+'Tripo-A-v1/00-Turnaround.png'],...four(old+'Tripo-A-v1/')], [['기존 설명',old+'Tripo-A-v1/README.md'],...current],'sheet');
