using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileConfig", menuName = "Configs/ProjectileConfig")]
public class ProjectileConfig : ScriptableObject
{
    [SerializeField] private ProjectileCode _code;
    [SerializeField] private EffectCode[] _effects;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private float _size;
    [SerializeField] private Vector2 _hitbox;

    public ProjectileCode Code => _code;
    public EffectCode[] Effects => _effects;
    public Sprite Sprite => _sprite;
    public float Size => _size;
    public Vector2 Hitbox => _hitbox;
}