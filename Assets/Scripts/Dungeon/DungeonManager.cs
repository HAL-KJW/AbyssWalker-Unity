using System;
using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 던전 진행: 방을 하나씩 생성 → 클리어 → 출구 선택 → 다음 방
/// 이전 방은 제거, NavMesh는 방마다 다시 굽기
/// </summary>
public class DungeonManager : MonoBehaviour
{
    public static DungeonManager Instance { get; private set; } // 현재 씬의 던전. 허브에는 없다

    [SerializeField] private DungeonData data;
    [Tooltip("방을 넣을 부모 (위치 기준)")]
    [SerializeField] private Transform roomRoot;
    [Tooltip("공용 바닥과 NavMesh. 자체 NavMeshSurface가 있는 방에서는 이 오브젝트를 끈다.")]
    [SerializeField] private NavMeshSurface navMeshSurface;
    [Header("개발용")]
    [Tooltip("첫 방에서 샘플 방으로 교체한다. 일반 방 목록에는 넣지 않는다.")]
    [SerializeField] private RoomController sampleRoom;
    [SerializeField] private Key sampleRoomTestKey = Key.F7;
    [SerializeField] private Key bossTestKey = Key.F8;
    [Tooltip("테스트 장비를 들고 샘플 방으로 이동한다.")]
    [SerializeField] private Key loadoutTestKey = Key.F6;

    private GameCore _core;

    private RoomController _room;
    private RoomController _lastPrefab;
    private bool _transitioning;

    public int RoomIndex { get; private set; } = -1; // 0부터
    public int TotalRooms => data.TotalRooms;
    public bool IsCleared { get; private set; }

    public event Action<int> OnRoomEntered; // 방 번호(0부터)
    public event Action OnDungeonCleared;

    private void Awake() => Instance = this;

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        _core = GameCore.Instance;
        EnterRoom(0, data.firstReward);
        _core.SnapCamera();
    }

    private void Update()
    {
        // 에디터와 개발 빌드에서만 테스트 키를 읽는다.
        if (!Debug.isDebugBuild) return;
        var keyboard = Keyboard.current;
        if (keyboard == null || _transitioning || _core.IsTraveling || _room == null || RoomIndex >= TotalRooms - 1) return;
        bool testRoom = sampleRoomTestKey != Key.None && keyboard[sampleRoomTestKey].wasPressedThisFrame;
        bool testBoss = bossTestKey != Key.None && keyboard[bossTestKey].wasPressedThisFrame;
        bool testWeapons = data.testLoadout && _core.Player.Loadout.Current != data.testLoadout
            && loadoutTestKey != Key.None && keyboard[loadoutTestKey].wasPressedThisFrame;
        if (!testRoom && !testBoss && !testWeapons) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        bool canSample = RoomIndex == 0 && sampleRoom && _room.CurrentState != RoomController.State.Cleared;
        if (testWeapons && canSample)
        {
            if (!_core.Player.Loadout.TryEquip(data.testLoadout)) return;
            testRoom = true;
        }
        if (testRoom && canSample && _lastPrefab != sampleRoom)
        {
            _room.EndCombat();
            LoadRoom(sampleRoom, data.firstReward, false);
            OnRoomEntered?.Invoke(RoomIndex);
            return;
        }

        if (!testBoss || data.finalRoom == null) return;
        _room.EndCombat();
        EnterRoom(TotalRooms - 1, null);
        _room.Begin();
    }

    private IEnumerator Transition(Action changeRoom)
    {
        _transitioning = true;
        yield return _core.Fader.FadeOut();
        changeRoom();
        yield return _core.Fader.FadeIn();
        _transitioning = false;
    }

    private void EnterRoom(int index, RewardData reward)
    {
        RoomIndex = index;
        bool isFinal = RoomIndex == data.TotalRooms - 1;
        LoadRoom(isFinal && data.finalRoom != null ? data.finalRoom : PickRoom(), reward, isFinal);
        OnRoomEntered?.Invoke(RoomIndex);
    }

    private void LoadRoom(RoomController prefab, RewardData reward, bool isFinal)
    {
        UnloadRoom();
        _lastPrefab = prefab;
        _room = Instantiate(prefab, roomRoot.position, roomRoot.rotation, roomRoot);
        _room.Setup(reward, isFinal);
        if (isFinal) _room.OnRoomCleared += CompleteDungeon;
        SetupExits(isFinal);

        // 자체 바닥을 쓰는 방에서는 공용 바닥의 충돌과 경로도 함께 제외한다.
        bool ownFloor = _room.TryGetComponent(out NavMeshSurface roomSurface);
        navMeshSurface.gameObject.SetActive(!ownFloor);
        if (_room.TryGetComponent(out RoomOcclusion occlusion)) occlusion.SetTarget(_core.Player.transform);
        Physics.SyncTransforms();
        (ownFloor ? roomSurface : navMeshSurface).BuildNavMesh();
        _core.Player.MoveTo(_room.PlayerSpawn);
    }

    private void SetupExits(bool isFinal)
    {
        RoomExit[] exits = _room.Exits;
        for (int i = 0; i < exits.Length; i++)
        {
            bool leadsToBoss = RoomIndex == TotalRooms - 2;
            exits[i].Setup(!isFinal, isFinal || leadsToBoss ? null : PickReward(i), leadsToBoss);
            if (!isFinal) exits[i].Entered += HandleExitEntered;
        }
    }

    private void CompleteDungeon()
    {
        _room.OnRoomCleared -= CompleteDungeon;
        IsCleared = true;
        OnDungeonCleared?.Invoke();
        if (data.hubPortal == null)
        {
            GameManager.Instance.SetState(GameState.Cleared);
            return;
        }

        var portal = Instantiate(data.hubPortal, _room.transform, false);
        portal.Open(_core.Player.Input, _core.View.transform);
    }

    private void UnloadRoom()
    {
        if (_room == null) return;
        // 프레임 끝에 파괴되므로 다음 방의 충돌과 경로 계산에서 먼저 뺀다.
        _room.gameObject.SetActive(false);
        Destroy(_room.gameObject);
        _room = null;
    }

    private void HandleExitEntered(RoomExit exit)
    {
        if (_transitioning) return;
        foreach (RoomExit e in _room.Exits) e.Entered -= HandleExitEntered;

        StartCoroutine(Transition(() => EnterRoom(RoomIndex + 1, exit.NextReward)));
    }

    private RoomController PickRoom()
    {
        RoomController[] pool = data.roomPool;
        if (pool.Length == 1) return pool[0];

        RoomController pick;
        do pick = pool[UnityEngine.Random.Range(0, pool.Length)];
        while (pick == _lastPrefab); // 같은 방 연속 방지
        return pick;
    }

    // 문마다 다른 보상이 나오도록 순서대로 섞어서 배정
    private RewardData PickReward(int exitIndex)
    {
        RewardData[] pool = data.rewardPool;
        if (exitIndex == 0) _rewardOffset = UnityEngine.Random.Range(0, pool.Length);
        return pool[(_rewardOffset + exitIndex) % pool.Length];
    }
    private int _rewardOffset;
}
