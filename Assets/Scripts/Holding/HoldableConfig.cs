using UnityEngine;

[CreateAssetMenu(fileName = "HoldableConfig", menuName = "Configs/HoldableConfig")]
public class HoldableConfig : ScriptableObject
{
    [SerializeField] private float _holdDistance = 1f;
    [SerializeField] private Vector2 _hitboxSize = Vector2.one;
    [SerializeField] private float _size = 1f;
    [SerializeField] private float _releaseForce = 1f;
    [SerializeField] private float _spinForce = 1f;

    public float HoldDistance => _holdDistance;
    public Vector2 HitboxSize => _hitboxSize;
    public float Size => _size;
    public float ReleaseForce => _releaseForce;
    public float SpinForce => _spinForce;
}