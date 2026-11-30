using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Floor : MonoBehaviour
{
    [SerializeField] private GameObject _roomPrefab;
    private FloorConfig _floorConfig;
    private Vector2Int[] _layout;

    public void Generate(FloorConfig floorConfig)
    {
        _floorConfig = floorConfig;
        _layout = 
            MapLayoutGenerator.GenerateLayout(
                Random.Range(
                    _floorConfig.MinRoomCount, 
                    _floorConfig.MaxRoomCount + 1
                )
            );

        foreach (var room in _layout)
            SpawnRoom(room);
    }

    private void SpawnRoom(Vector2Int position)
    {
        var room = Instantiate(_roomPrefab);
        room.name = $"Room_{position.x}_{position.y}";
        room.transform.SetParent(transform);
        room.transform.localPosition = new Vector2(position.x, position.y) * new Vector2(18, 10);
        room.AddComponent<Room>().Initialize(_floorConfig.RoomConfig, GetAdjacents(position));
    }

    private DirectionCode[] GetAdjacents(Vector2Int position)
    {
        var adjacents = new List<DirectionCode>();

        if (HasRoomAt(position + Vector2Int.up))
            adjacents.Add(DirectionCode.Up);
        if (HasRoomAt(position + Vector2Int.down))
            adjacents.Add(DirectionCode.Down);
        if (HasRoomAt(position + Vector2Int.left))
            adjacents.Add(DirectionCode.Left);
        if (HasRoomAt(position + Vector2Int.right))
            adjacents.Add(DirectionCode.Right);

        return adjacents.ToArray();
    }

    private bool HasRoomAt(Vector2Int position) =>
        _layout.Contains(position);
}