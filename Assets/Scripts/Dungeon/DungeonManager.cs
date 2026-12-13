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
    [Tooltip("방 바닥 NavMesh (방 생성 후 다시 굽기)")]
    [SerializeField] private NavMeshSurface navMeshSurface;
    [SerializeField] private ScreenFader fader;
    [Header("개발용")]
    [SerializeField] private Key bossTestKey = Key.F8;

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
        if (keyboard == null || bossTestKey == Key.None || !keyboard[bossTestKey].wasPressedThisFrame) return;
        if (_transitioning || _room == null || RoomIndex >= TotalRooms - 1 || data.finalRoom == null) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        _room.CancelCombatForBossTest();
        EnterRoom(TotalRooms - 1, null);
        _room.Begin();
    }

    private IEnumerator EnterNextRoom(RewardData reward)
    {
        _transitioning = true;
        if (fader != null) yield return fader.FadeOut();
        EnterRoom(RoomIndex + 1, reward);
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
        if (_room != null)
        {
            _room.gameObject.SetActive(false); // Destroy는 프레임 끝이라 먼저 꺼서 NavMesh 굽기에서 제외
            Destroy(_room.gameObject);
        }
        _lastPrefab = prefab;
        _room = Instantiate(prefab, roomRoot.position, roomRoot.rotation, roomRoot);
        _room.SetReward(isFinal ? null : reward);
        if (isFinal) _room.OnRoomCleared += CompleteDungeon;
        SetupExits(isFinal);

        navMeshSurface.BuildNavMesh();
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
        GameManager.Instance.SetState(GameState.Cleared);
    }

    private void HandleExitEntered(RoomExit exit)
    {
        if (_transitioning) return;
        foreach (RoomExit e in _room.Exits) e.Entered -= HandleExitEntered;

        StartCoroutine(EnterNextRoom(exit.NextReward));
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
        player.linearVelocity = Vector3.zero;
        player.position = spawn.position;
        player.rotation = spawn.rotation;
        player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
        Physics.SyncTransforms();
    }
}
