using UnityEngine;

[CreateAssetMenu(fileName = "RoomConfig", menuName = "ScriptableObjects/RoomConfig", order = 1)]
public class RoomConfig : ScriptableObject
{
    [SerializeField] private Sprite _wallSprite;
    [SerializeField] private Sprite _doorSprite;
    [SerializeField] private Sprite[] _groundSprites;

    public Sprite WallSprite => _wallSprite;
    public Sprite DoorSprite => _doorSprite;
    public Sprite[] GroundSprites => _groundSprites;
}