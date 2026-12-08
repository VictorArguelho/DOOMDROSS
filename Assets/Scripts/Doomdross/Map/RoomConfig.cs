using UnityEngine;

[CreateAssetMenu(fileName = "RoomConfig", menuName = "ScriptableObjects/RoomConfig", order = 1)]
public class RoomConfig : ScriptableObject
{
    [SerializeField] private Sprite[] _wallSprites;
    [SerializeField] private Animation _doorOpenAnimation;
    [SerializeField] private Sprite[] _groundSprites;

    public Sprite[] WallSprites => _wallSprites;
    public Animation DoorOpenAnimation => _doorOpenAnimation;
    public Sprite[] GroundSprites => _groundSprites;
}