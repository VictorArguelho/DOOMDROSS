using UnityEngine;

[CreateAssetMenu(fileName = "FloorConfig", menuName = "ScriptableObjects/FloorConfig", order = 1)]
public class FloorConfig : ScriptableObject
{
    [SerializeField] private RoomConfig _roomConfig;
    [SerializeField] private int _minRoomCount;
    [SerializeField] private int _maxRoomCount;

    public RoomConfig RoomConfig => _roomConfig;
    public int MinRoomCount => _minRoomCount;
    public int MaxRoomCount => _maxRoomCount;
}