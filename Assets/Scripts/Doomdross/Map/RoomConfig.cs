using UnityEngine;

[CreateAssetMenu(fileName = "RoomConfig", menuName = "ScriptableObjects/RoomConfig", order = 1)]
public class RoomConfig : ScriptableObject
{
    [Header("Layout")]
    [SerializeField] private Sprite[] _wallSprites;
    [SerializeField] private Animation _doorOpenAnimation;
    [SerializeField] private Sprite[] _groundSprites;

    [Header("Game")]
    [SerializeField] private EnemyCode[] _enemies;
    [SerializeField, Min(1)] private int _difficulty;

    public Sprite[] WallSprites => _wallSprites;
    public Animation DoorOpenAnimation => _doorOpenAnimation;
    public Sprite[] GroundSprites => _groundSprites;

    public EnemyCode[] Enemies => _enemies;
    public int Difficulty => _difficulty;
}