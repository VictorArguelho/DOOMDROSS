using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Weapon : Holdable
{
    private WeaponConfig _config;
    private Cooldown _attackCooldown;
    private Cooldown _reloadCooldown;

    public TeamCode Target { get; set; }
    public List<Modifiers> Modifiers { get; } = new();

    public int AttacksLeft { get; private set; }
    public bool IsAbleToAttack =>
        !IsReloading &&
        _attackCooldown.IsReady &&
        _reloadCooldown.IsReady &&
        AttacksLeft > 0;
    public bool IsReloading { get; private set; } = false;
    public float ReloadProgress => _reloadCooldown.Progress;
    public abstract Sprite DefaultSprite { get; }

    public WeaponCode WeaponCode => _config.WeaponCode;
    public ProjectileCode ProjectileCode => _config.ProjectileConfig.Code;
    public int AttackCapacity => _config.AttacksCount;

    public event Action<float, Direction> OnRecoil;
    public event Action<WeaponCode> OnAttack;

    public event Action<WeaponCode> OnReloadStart;
    public event Action<WeaponCode> OnReloadEnd;

    protected override void Update()
    {
        base.Update();

        if (IsReloading && _reloadCooldown.IsReady)
            FinishReload();
    }

    protected void Initialize(WeaponConfig config)
    {
        base.SetConfig(config.HoldableConfig);

        _config = config;

        AttacksLeft = _config.AttacksCount;

        _attackCooldown = CreateCooldown(1f / Mathf.Max(_config.FireRate, 0.0001f));
        _reloadCooldown = CreateCooldown(_config.ReloadCooldown);
    }

    protected override void Release()
    {
        base.Release();
        IsReloading = false;
    }

    public virtual bool TryAttack()
    {
        if (IsReloading)
            return false;

        if (AttacksLeft <= 0)
        {
            StartReload();
            return false;
        }

        if (_attackCooldown.IsReady)
        {
            PerformAttack();
            return true;
        }

        return false;
    }

    protected virtual void PerformAttack()
    {
        AttacksLeft--;
        _attackCooldown.RestartCooldown();
        OnRecoil?.Invoke(_config.Recoil, new(HoldDirection.Degrees + 180f));
        OnAttack?.Invoke(_config.WeaponCode);
        SpawnProjectile();
    }

    public virtual void StartReload()
    {
        if (AttacksLeft >= _config.AttacksCount)
            return;

        if (IsReloading)
            return;

        IsReloading = true;
        _reloadCooldown.RestartCooldown();
        OnReloadStart?.Invoke(_config.WeaponCode);
    }

    protected virtual void FinishReload()
    {
        AttacksLeft += Math.Clamp(
            GetReloadAmount(_config.AttacksCount - AttacksLeft), 
            0, 
            _config.AttacksCount
        );
        IsReloading = false;
        OnReloadEnd?.Invoke(_config.WeaponCode);
    }

    protected abstract int GetReloadAmount(int missingAttacks);

    private void SpawnProjectile() =>
        ProjectilesSpawner.SpawnProjectile(
            _config.ProjectileConfig,
            Modifiers.ToArray(),
            transform.position,
            HoldDirection,
            _config.ProjectileSpeed,
            Target,
            _config.Damage
        );
}