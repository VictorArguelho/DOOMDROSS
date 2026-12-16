using System;
using UnityEngine;

public class MapManager : Singleton<MapManager>
{
    [SerializeField] FloorConfig[] _floors;

    public static int CurrentFloor { get; private set; } = 0;
    public static bool IsDoorsOpen => FloorManager.IsDoorsOpen;

    public static event Action<int> OnChangeFloor;
    public static event Action<Vector2Int, Direction> OnRoomChange;
    public static event Action<Vector2Int> OnRoomConclued;
    public static event Action<Vector2Int> OnDoorsOpen;
    public static event Action<Vector2Int> OnDoorsClose;

    protected override void Awake()
    {
        base.Awake();

        FloorManager.OnRoomChange += (newPosition, enterDirection) => 
            OnRoomChange?.Invoke(newPosition, enterDirection);

        FloorManager.OnDoorsOpen += (roomPosition) => 
            OnDoorsOpen?.Invoke(roomPosition);

        FloorManager.OnDoorsClose += (roomPosition) =>
            OnDoorsClose?.Invoke(roomPosition);

        FloorManager.OnConclued += (roomPosition) =>
            OnRoomConclued?.Invoke(roomPosition);
    }

    private void Start() =>
        GenerateCurrentFloor();

    public static void OpenDoors() =>
        FloorManager.OpenDoors();

    public static void CloseDoors() =>
        FloorManager.CloseDoors();

    public static void NextFloor()
    {
        if (CurrentFloor >= Instance._floors.Length - 1)
            return;

        CurrentFloor++;
        GenerateCurrentFloor();
    }

    public static void BackFloor()
    {
        if (CurrentFloor <= 0)
            return;

        CurrentFloor--;
        GenerateCurrentFloor();
    }

    private static void GenerateCurrentFloor()
    {
        FloorManager.Regenerate(Instance._floors[CurrentFloor]);
        OnChangeFloor?.Invoke(CurrentFloor);
    }
}