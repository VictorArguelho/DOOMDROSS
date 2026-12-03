using System;
using System.Collections.Generic;
using UnityEngine;

public class FloorManager : Singleton<FloorManager>
{
    private Vector2Int _currentRoom;
    private readonly Dictionary<Vector2Int, Room> _rooms = new();

    public bool IsDoorsOpen => _rooms[_currentRoom].IsDoorsOpen;

    public event Action<Vector2Int, Direction> OnRoomChange;
    public event Action<Vector2Int> OnDoorsOpen;
    public event Action<Vector2Int> OnDoorsClose;

    public void Regenerate(FloorConfig config)
    {
        Clear();
        Generate(config);
    }

    public void Generate(FloorConfig config)
    {
        _currentRoom = Vector2Int.zero;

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

        OnRoomChange?.Invoke(_currentRoom, Direction.Zero);
    }

    public void Clear()
    {
        foreach (var room in GetComponentsInChildren<Room>())
            Destroy(room.gameObject);

        _rooms.Clear();
    }

    public void OpenDoors() =>
        _rooms[_currentRoom].OpenDoors();

    public void CloseDoors() =>
        _rooms[_currentRoom].CloseDoors();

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

        _rooms.Add(position, room);
    }

    private void Goto(Direction direction)
    {
        _currentRoom += new Vector2Int(
            (int)direction.Vector.x, 
            (int)direction.Vector.y
        );

        OnRoomChange?.Invoke(
            _currentRoom, 
            new(direction * -1f)
        );
    }
}