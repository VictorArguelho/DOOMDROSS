using UnityEngine;

[CreateAssetMenu(menuName = "Configs/Floating Motion")]
public class FloatingMotionConfig : ScriptableObject
{
    [Header("Direction")]
    [SerializeField] private Vector2 _rotationRange = new(0f, 360f);

    [Header("Movement")]
    [SerializeField, Min(0f)] private float _force = 0.5f;
    [SerializeField, Min(0f)] private float _duration = 2f;
    [SerializeField, Min(0f)] private float _returnDuration = 2f;

    public Vector2 RotationRange => _rotationRange;
    public float Force => _force;
    public float Duration => _duration;
    public float ReturnDuration => _returnDuration;
}