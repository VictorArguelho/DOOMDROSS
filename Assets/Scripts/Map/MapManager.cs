using System;
using UnityEngine;

public class MapManager : Singleton<MapManager>
{
    [SerializeField] FloorConfig[] _floors;

    private int _currentFloor = 0;

    public bool IsDoorsOpen => FloorManager.Instance.IsDoorsOpen;

    public event Action<int> OnChangeFloor;
    public event Action<Vector2Int, Direction> OnRoomChange;
    public event Action<Vector2Int> OnDoorsOpen;
    public event Action<Vector2Int> OnDoorsClose;

    protected override void Awake()
    {
        base.Awake();

        FloorManager.Instance.OnRoomChange += (newPosition, enterDirection) => 
            OnRoomChange?.Invoke(newPosition, enterDirection);

        FloorManager.Instance.OnDoorsOpen += (roomPosition) => 
            OnDoorsOpen?.Invoke(roomPosition);

        FloorManager.Instance.OnDoorsClose += (roomPosition) =>
            OnDoorsClose?.Invoke(roomPosition);
    }

    private void Start() =>
        GenerateCurrentFloor();

    public void OpenDoors() =>
        FloorManager.Instance.OpenDoors();

    public void CloseDoors() =>
    FloorManager.Instance.CloseDoors();

    public void NextFloor()
    {
        if (_currentFloor >= _floors.Length - 1)
            return;

        _currentFloor++;
        GenerateCurrentFloor();
    }

    public void BackFloor()
    {
        if (_currentFloor <= 0)
            return;

        _currentFloor--;
        GenerateCurrentFloor();
    }

    private void GenerateCurrentFloor()
    {
        FloorManager.Instance.Regenerate(_floors[_currentFloor]);
        OnChangeFloor?.Invoke(_currentFloor);
    }
}