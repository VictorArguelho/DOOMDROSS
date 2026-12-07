using UnityEngine;

public class FloatingMotion : PausableBehaviour
{
    private const float MIN_DIRECTION_DISTANCE_PERCENT = 0.25f;

    [SerializeField] private FloatingMotionConfig _config;

    private Cooldown _movementCooldown;
    private Cooldown _returnCooldown;

    private MotionState _state;

    private Vector3 _initialPosition;
    private Vector3 _targetPosition;

    private float _lastAngle;
    private bool _hasPreviousAngle;

    protected override void Awake()
    {
        base.Awake();

        _initialPosition = transform.localPosition;

        _movementCooldown = CreateCooldown(
            _config.Duration,
            TimeType.Unpaused
        );

        _returnCooldown = CreateCooldown(
            _config.ReturnDuration,
            TimeType.Unpaused
        );

        _movementCooldown.OnCooldownEnd += StartReturning;
        _returnCooldown.OnCooldownEnd += StartNextMovement;

        StartNextMovement();
    }

    protected override void UnpausedUpdate()
    {
        switch (_state)
        {
            case MotionState.Moving:
                UpdateMovement();
                break;

            case MotionState.Returning:
                UpdateReturn();
                break;
        }
    }

    private void StartNextMovement()
    {
        Vector2 rotationRange = _config.RotationRange;

        float minDistance = Mathf.Abs(rotationRange.y - rotationRange.x)
            * MIN_DIRECTION_DISTANCE_PERCENT;

        float angle;

        do
        {
            angle = Random.Range(
                rotationRange.x,
                rotationRange.y
            );

        } while (_hasPreviousAngle &&
                 GetAngularDistance(angle, _lastAngle) < minDistance);

        _lastAngle = angle;
        _hasPreviousAngle = true;

        Vector3 direction = new(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad),
            0f
        );

        _targetPosition = _initialPosition + direction * _config.Force;

        _state = MotionState.Moving;

        _movementCooldown.StartCooldown();

    }

    private float GetAngularDistance(float angleA, float angleB)
    {
        return Mathf.Abs(Mathf.DeltaAngle(angleA, angleB));
    }

    private void StartReturning()
    {
        _state = MotionState.Returning;

        _returnCooldown.StartCooldown();
    }

    private void UpdateMovement()
    {
        float progress = _movementCooldown.Progress;

        transform.localPosition = Vector3.Lerp(
            _initialPosition,
            _targetPosition,
            Smooth(progress)
        );
    }

    private void UpdateReturn()
    {
        float progress = _returnCooldown.Progress;

        transform.localPosition = Vector3.Lerp(
            _targetPosition,
            _initialPosition,
            Smooth(progress)
        );
    }

    private float Smooth(float value)
    {
        return Mathf.SmoothStep(0f, 1f, value);
    }
}