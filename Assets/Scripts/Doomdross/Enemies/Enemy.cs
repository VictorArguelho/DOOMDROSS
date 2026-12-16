using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(Defense))]
public abstract class Enemy : PausableBehaviour
{
    private const float LOW_SPEED_TIME_AFTER_HIT = 1f;
    private const float TIME_TO_START_MOVE = 1f;

    [SerializeField] private EnemyConfig _config;

    private Cooldown _startMoveCooldown;
    private Cooldown _lowSpeedAfterHit;
    private Cooldown _emitSound;

    protected EnemyConfig Config => _config;
    protected SpriteRenderer Renderer { get; private set; }
    protected Defense Defense { get; private set; }
    protected Movement Movement { get; private set; }

    protected Direction ToPlayerDirection => new(Player.Instance.transform.position - transform.position);
    protected float CurrentSpeed => _config.Speed * _lowSpeedAfterHit.Progress * MoveForce;
    protected bool IsInStartDelayToMove { get; private set; } = true;

    protected Direction MoveDirection { get; set; }
    protected float MoveForce { get; set; }

    public event Action<EnemyCode> OnDie;
    public event Action<EnemyCode> OnAttack;
    public event Action<EnemyCode> OnEmitSound;

    protected override void Awake()
    {
        base.Awake();

        Renderer = GetComponent<SpriteRenderer>();
        Defense = GetComponent<Defense>();
        Movement = GetComponent<Movement>();

        Defense.MaxLife = _config.Life;
        Defense.HealAllLife();
        Defense.OnLifeOver += HandleDie;

        Movement.Speed = _config.Speed;

        _startMoveCooldown = CreateCooldown(TIME_TO_START_MOVE);
        _lowSpeedAfterHit = CreateCooldown(LOW_SPEED_TIME_AFTER_HIT);
        _emitSound = CreateCooldown(GetEmitSoundTime());

        _startMoveCooldown.OnCooldownEnd += () => IsInStartDelayToMove = false;
        _startMoveCooldown.OnCooldownEnd += StartMove;
        _startMoveCooldown.StartCooldown();

        _emitSound.OnCooldownEnd += HandleEmitSound;
        _emitSound.StartCooldown();
    }

    protected abstract void StartMove();

    protected override void UnpausedUpdate()
    {
        Renderer.flipX = ToPlayerDirection.Vector.x < 0f;

        Movement.Freeze = IsInStartDelayToMove;

        if (IsInStartDelayToMove)
            return;

        Movement.Speed = CurrentSpeed;
        Movement.Direction = MoveDirection;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            HitPlayer();
    }

    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            HitPlayer();
    }

    protected virtual void HitPlayer()
    {
        var attackSucefull = Player.Defense.TryTakeDamage(
            _config.Damage,
            ToPlayerDirection,
            _config.Knockback,
            _config.Effect.EffectCode == DefenseEffectCode.None ? null : new[] { _config.Effect },
            out var effectWasApplied
        );

        if (attackSucefull)
        {
            OnAttack?.Invoke(_config.Code);
            _lowSpeedAfterHit.RestartCooldown();
        }
    }

    private void HandleDie()
    {
        OnDie?.Invoke(_config.Code);
        Destroy(gameObject);
    }

    private void HandleEmitSound()
    {
        OnEmitSound?.Invoke(_config.Code);

        _emitSound.Duration = GetEmitSoundTime();
        _emitSound.RestartCooldown();
    }

    private float GetEmitSoundTime() =>
        UnityEngine.Random.Range(2f, 4f);
}