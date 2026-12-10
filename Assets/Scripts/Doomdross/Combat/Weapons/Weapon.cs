using System;
using UnityEngine;

public abstract class Weapon : Holdable
{
    private WeaponConfig _config;
    private Cooldown _attackCooldown;
    private Cooldown _reloadCooldown;

    public TeamCode Target { get; set; }
    public Modifiers[] Modifiers { get; set; }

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
    public ProjectileCode ProjectileCode => _config.ProjectileConfig.Config.Code;
    public int AttackCapacity => _config.AttacksCount;

    public event Action<Direction, float> OnRecoil;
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
        OnRecoil?.Invoke(new(HoldDirection.Degrees + 180f), _config.Recoil);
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
        ProjectileSpawner.SpawnProjectile(
            GetProjectileData(),
            transform.position,
            Modifiers
        );

    private ProjectileData GetProjectileData() =>
        new(
            _config.ProjectileConfig.Config,
            Target,

            HoldDirection,
            _config.ProjectileSpeed,
            _config.Damage,

            null
        );
}