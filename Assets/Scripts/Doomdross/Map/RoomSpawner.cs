using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoomSpawner : Singleton<RoomSpawner>
{
    private static GameObject _roomPrefab;
    private static GameObject RoomPrefab => _roomPrefab ??= Resources.Load<GameObject>("Prefabs/Room");

    public static Room SpawnRoom(
        Vector2Int position, 
        FloorConfig config, 
        Vector2Int[] layout, 
        Transform parent
    )
    {
        var room = Instantiate(RoomPrefab);
        room.name = $"Room_{position.x}_{position.y}";
        room.transform.SetParent(parent);
        room.transform.localPosition = new Vector3(
            position.x * 18f,
            position.y * 10f,
            0f
        );
        var roomComponent = room.AddComponent<Room>();
        roomComponent.Initialize(config.RoomConfig, GetAdjacents(position, layout), position);
        return roomComponent;
    }

    private static DirectionCode[] GetAdjacents(Vector2Int position, Vector2Int[] layout)
    {
        var adjacents = new List<DirectionCode>();

        if (HasRoomAt(position + Vector2Int.up, layout))
            adjacents.Add(DirectionCode.Up);
        if (HasRoomAt(position + Vector2Int.down, layout))
            adjacents.Add(DirectionCode.Down);
        if (HasRoomAt(position + Vector2Int.left, layout))
            adjacents.Add(DirectionCode.Left);
        if (HasRoomAt(position + Vector2Int.right, layout))
            adjacents.Add(DirectionCode.Right);

        return adjacents.ToArray();
    }

    private static bool HasRoomAt(Vector2Int position, Vector2Int[] layout) =>
        layout.Contains(position);
}