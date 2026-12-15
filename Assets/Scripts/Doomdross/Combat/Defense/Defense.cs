using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Movement))]
public class Defense : PausableBehaviour
{
    private Movement _movement;
    private Cooldown _ivulnerabilityCooldown;
    private readonly HashSet<DefenseEffectCode> _currentEffectsCode = new();
    private readonly Dictionary<Effect, Cooldown> _currentEffects = new();

    private float _ivulnerabilityTime = 0f;

    private int _maxLife;
    private int _currentLife;
    private float _resistance;

    public int MaxLife
    {
        get => _maxLife;
        set
        {
            _maxLife = Math.Max(0, value);
            CurrentLife = CurrentLife;
        }
    }
    public int CurrentLife
    {
        get => _currentLife;
        private set => _currentLife = Math.Clamp(value, 0, MaxLife);
    }
    public int MissingLife => MaxLife - CurrentLife;
    public float Resistance
    {
        get => _resistance;
        set => _resistance = Mathf.Clamp01(value);
    }
    public float IvulnerabilityTime
    {
        get => _ivulnerabilityTime;
        set
        {
            _ivulnerabilityTime = Mathf.Max(0f, value);

            if (_ivulnerabilityCooldown != null)
                _ivulnerabilityCooldown.Duration = _ivulnerabilityTime;
        }
    }
    public bool IsVulnerable { get; set; } = true;

    public event Action OnLifeOver;
    public event Action<int, int> OnTakeDamage;
    public event Action<int, int> OnHeal;
    public event Action<DefenseEffectCode> OnEffectApply;
    public event Action<DefenseEffectCode> OnEffectTick;

    protected override void Awake()
    {
        base.Awake();

        _movement = GetComponent<Movement>();
        _ivulnerabilityCooldown = CreateCooldown(_ivulnerabilityTime);
    }

    public void HealAllLife() =>
        CurrentLife = MaxLife;

    public void Heal(int amount)
    {
        if (amount <= 0 || MissingLife <= 0)
            return;

        var healAmount = Math.Min(MissingLife, amount);

        CurrentLife += healAmount;
        OnHeal?.Invoke(amount, healAmount);
    }

    public bool TryTakeDamage(int damage, Direction direction, float force)
    {
        if (damage <= 0)
            return false;

        if (!IsVulnerable)
            return false;

        if (_ivulnerabilityCooldown.IsOnCooldown)
            return false;

        if (CurrentLife == 0)
            return false;

        TakeDamage(damage, direction, force);

        return true;
    }

    public bool TryTakeDamage(
        int damage, 
        Direction direction,
        float force,
        DefenseEffectData[] effects,
        out bool effectWasApplied
    )
    {
        effectWasApplied = false;

        if (!TryTakeDamage(damage, direction, force))
            return false;

        if (effects == null)
            return true;

        if (effects == Array.Empty<DefenseEffectData>())
            return true;

        foreach (var effect in effects)
        {
            if (_currentEffectsCode.Contains(effect.EffectCode))
                continue;

            TakeEffect(effect);
            effectWasApplied = true;
        }

        return true;
    }

    private void TakeDamage(int damage, Direction direction, float force)
    {
        var amount = Mathf.FloorToInt(damage * (1f - Resistance));
        amount = Math.Min(CurrentLife, amount);

        CurrentLife -= amount;
        _movement.AddImpulse(direction, force);
        OnTakeDamage?.Invoke(damage, amount);

        if (CurrentLife == 0)
            OnLifeOver?.Invoke();
        else if (IvulnerabilityTime != 0f)
            _ivulnerabilityCooldown.RestartCooldown();
    }

    private void TakeEffect(DefenseEffectData effectData)
    {
        var effect = new Effect(effectData);
        var cooldown = CreateCooldown(effect.data.TickInterval, TimeType.Unpaused, true);

        cooldown.OnCooldownEnd += () => EffectTick(effect);

        _currentEffectsCode.Add(effectData.EffectCode);
        _currentEffects.Add(effect, cooldown);

        OnEffectApply?.Invoke(effectData.EffectCode);
    }

    private void EffectTick(Effect effect)
    {
        var data = effect.data;

        if (effect.ticks >= data.TickCount)
            return;

        ApplyEffect(data);
        effect.ticks++;

        OnEffectTick?.Invoke(data.EffectCode);

        if (effect.ticks >= data.TickCount)
        {
            UnapplyEffect(data);

            Destroy(_currentEffects[effect]);

            _currentEffectsCode.Remove(data.EffectCode);
            _currentEffects.Remove(effect);
        }
    }

    private void ApplyEffect(DefenseEffectData effect)
    {
        if (CurrentLife == 0)
            return;

        if (effect.EffectCode == DefenseEffectCode.Slowness)
            _movement.SpeedModifier = effect.SpeedRatio;

        if (effect.DealDamage)
        {
            TakeDamage(
                UnityEngine.Random.Range(effect.MinDamage, effect.MaxDamage + 1),
                Direction.Zero,
                0f
            );
        }
    }

    private void UnapplyEffect(DefenseEffectData effect)
    {
        if (effect.EffectCode == DefenseEffectCode.Slowness)
            _movement.SpeedModifier = 1f;
    }

    private class Effect
    {
        public readonly DefenseEffectData data;
        public int ticks;

        public Effect(DefenseEffectData effectData)
        {
            data = effectData;
            ticks = 0;
        }
    }
}