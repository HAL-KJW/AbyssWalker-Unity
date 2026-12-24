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
    [SerializeField] private DungeonData data;
    [SerializeField] private Rigidbody player;
    [Tooltip("방을 넣을 부모 (위치 기준)")]
    [SerializeField] private Transform roomRoot;
    [Tooltip("공용 바닥과 NavMesh. 자체 NavMeshSurface가 있는 방에서는 이 오브젝트를 끈다.")]
    [SerializeField] private NavMeshSurface navMeshSurface;
    [SerializeField] private ScreenFader fader;
    [Header("개발용")]
    [Tooltip("첫 방에서 샘플 방으로 교체한다. 일반 방 목록에는 넣지 않는다.")]
    [SerializeField] private RoomController sampleRoom;
    [SerializeField] private Key sampleRoomTestKey = Key.F7;
    [SerializeField] private Key bossTestKey = Key.F8;
    private WeaponTrial _trial;

    private RoomController _room;
    private RoomController _lastPrefab;
    private bool _transitioning;

    public int RoomIndex { get; private set; } = -1; // 0부터
    public int TotalRooms => data.TotalRooms;
    public bool IsCleared { get; private set; }

    public event Action<int> OnRoomEntered; // 방 번호(0부터)
    public event Action OnDungeonCleared;

    private void Start() => EnterRoom(0, data.firstReward);

    private void Update()
    {
        // 에디터와 개발 빌드에서만 테스트 키를 읽는다.
        if (!Debug.isDebugBuild) return;
        var keyboard = Keyboard.current;
        if (keyboard == null || _transitioning || _room == null || RoomIndex >= TotalRooms - 1) return;
        bool testRoom = sampleRoomTestKey != Key.None && keyboard[sampleRoomTestKey].wasPressedThisFrame;
        bool testBoss = bossTestKey != Key.None && keyboard[bossTestKey].wasPressedThisFrame;
        var weaponTrial = data.weaponTrial;
        bool testWeapons = weaponTrial && !_trial && weaponTrial.TestKey != Key.None
            && keyboard[weaponTrial.TestKey].wasPressedThisFrame;
        if (!testRoom && !testBoss && !testWeapons) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        bool canSample = RoomIndex == 0 && sampleRoom && _room.CurrentState != RoomController.State.Cleared;
        if (testWeapons && canSample)
        {
            var weapons = player.GetComponent<WeaponSystem>();
            if (weapons.IsSwapLocked) return;
            _trial = Instantiate(weaponTrial, player.transform, false);
            _trial.Equip(weapons);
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
        if (fader != null) yield return fader.FadeOut();
        changeRoom();
        if (fader != null) yield return fader.FadeIn();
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
        if (_room.TryGetComponent(out RoomOcclusion occlusion)) occlusion.SetTarget(player.transform);
        Physics.SyncTransforms();
        (ownFloor ? roomSurface : navMeshSurface).BuildNavMesh();
        MovePlayer(_room.PlayerSpawn);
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
        portal.Entered += HandlePortalEntered;
        portal.Open(player.GetComponent<InputReader>(), Camera.main.transform);
    }

    private void HandlePortalEntered(HubHall destination)
    {
        if (_transitioning) return;
        StartCoroutine(Transition(() => EnterHub(destination)));
    }

    private void EnterHub(HubHall destination)
    {
        _room.EndCombat();
        UnloadRoom();
        navMeshSurface.gameObject.SetActive(false);
        var hall = Instantiate(destination, roomRoot.position, roomRoot.rotation * destination.Rotation, roomRoot);
        MovePlayer(hall.PlayerSpawn);
        if (Camera.main.TryGetComponent(out CameraFollower follower)) follower.SetPositionImmediate();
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

    private void MovePlayer(Transform spawn)
    {
        if (_trial) _trial.CancelAction();
        player.linearVelocity = Vector3.zero;
        player.position = spawn.position;
        player.rotation = spawn.rotation;
        player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
        Physics.SyncTransforms();
    }
}
