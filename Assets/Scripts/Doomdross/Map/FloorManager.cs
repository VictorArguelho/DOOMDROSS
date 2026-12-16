using System;
using System.Collections.Generic;
using UnityEngine;

public class FloorManager : Singleton<FloorManager>
{
    private Vector2Int _currentRoomPosition;
    private readonly Dictionary<Vector2Int, Room> _rooms = new();
    private Room CurrentRoom => _rooms[_currentRoomPosition];

    public static bool IsDoorsOpen => Instance.CurrentRoom.IsDoorsOpen;

    public static event Action<Vector2Int, Direction> OnRoomChange;
    public static event Action<Vector2Int> OnConclued;
    public static event Action<Vector2Int> OnDoorsOpen;
    public static event Action<Vector2Int> OnDoorsClose;

    public static void Regenerate(FloorConfig config)
    {
        Clear();
        Generate(config);
    }

    public static void Generate(FloorConfig config) =>
        Instance.LocalGenerate(config);

    private void LocalGenerate(FloorConfig config)
    {
        _currentRoomPosition = Vector2Int.zero;

        var layout = GetLayout(config);

        foreach (var room in layout)
            ConfigRoom(
                RoomSpawner.SpawnRoom(
                    room,
                    config,
                    layout,
                    transform
                ),
                room
            );

        OnRoomChange?.Invoke(_currentRoomPosition, Direction.Zero);
    }

    public static void Clear() =>
        Instance.LocalClear();

    private void LocalClear()
    {
        foreach (var room in GetComponentsInChildren<Room>())
            Destroy(room.gameObject);

        _rooms.Clear();
    }

    public static void OpenDoors() =>
        Instance.CurrentRoom.OpenDoors();

    public static void CloseDoors() =>
        Instance.CurrentRoom.CloseDoors();

    private Vector2Int[] GetLayout(FloorConfig floorConfig) =>
        Layout.GenerateLayout(
            UnityEngine.Random.Range(
                floorConfig.MinRoomCount,
                floorConfig.MaxRoomCount + 1
            )
        );

    private void ConfigRoom(Room room, Vector2Int position)
    {
        room.OnPlayerExit += Goto;
        room.OnDoorsOpen += () => OnDoorsOpen?.Invoke(position);
        room.OnDoorsClose += () => OnDoorsClose?.Invoke(position);
        room.OnConclued += () => OnConclued?.Invoke(position);

        _rooms.Add(position, room);
    }

    private void Goto(Direction direction)
    {
        _currentRoomPosition += new Vector2Int(
            (int)direction.Vector.x, 
            (int)direction.Vector.y
        );

        OnRoomChange?.Invoke(
            _currentRoomPosition, 
            new(direction * -1f)
        );

        _rooms[_currentRoomPosition].PlayerEnter();
    }
}