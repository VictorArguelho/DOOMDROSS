using UnityEngine;

[RequireComponent(typeof(Defense))]
[RequireComponent(typeof(SpriteRenderer))]
public class DamageFlash : PausableBehaviour
{
    private SpriteRenderer _renderer;
    private Defense _defense;
    private Cooldown _effectCooldown;

    public float EffectTime { get; set; } = 0.8f;
    public float EffectTimeExponencialFactor { get; set; } = 2.5f;
    public float MinEffectTime = 0.01f;

    public Color FlashColor { get; set; } = new Color(0.4117647f, 0.4117647f, 1f);
    public bool IsFlash { get; private set; }

    private float _acumulatedEffectTime;
    private bool _lastIsFlash;
    private Color _lastColor;

    protected override void Awake()
    {
        base.Awake();

        _renderer = GetComponent<SpriteRenderer>();
        _defense = GetComponent<Defense>();
        _effectCooldown = CreateCooldown(1f);

        _defense.OnTakeDamage += (damage, takedDamage) => DoEffect(1);
        _effectCooldown.OnCooldownStart += () => IsFlash = !IsFlash;

        _lastColor = _renderer.color;
    }

    protected override void UnpausedUpdate()
    {
        if (IsFlash == _lastIsFlash)
            return;

        _renderer.color = IsFlash ? FlashColor : _lastColor;

        _lastIsFlash = IsFlash;
    }

    private void DoEffect(int activation)
    {
        if (activation == 1)
        {
            IsFlash = false;
            _acumulatedEffectTime = 0f;
        }

        _effectCooldown.ClearOnCooldownEndInscriptions();
        _effectCooldown.StopCooldown();

        var duration = EffectTime / Mathf.Pow(EffectTimeExponencialFactor, activation);
        _acumulatedEffectTime += duration;

        if (_acumulatedEffectTime >= EffectTime || duration <= MinEffectTime)
        {
            IsFlash = false;
            return;
        }

        _effectCooldown.Duration = duration;
        _effectCooldown.OnCooldownEnd += () => DoEffect(activation + 1);

        _effectCooldown.StartCooldown();
    }
}