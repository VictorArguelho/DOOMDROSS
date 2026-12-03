using UnityEngine;

public class Gun : Weapon
{
    private GunConfig _gunConfig;
    private ActivateAnimation _anim;

    public AmmoStorage AmmoStorage { get; set; }
    public override Sprite DefaultSprite => _gunConfig.Sprites[0];

    protected override void Update()
    {
        base.Update();

        _anim.Update();
    }

    public void Initialize(GunConfig config)
    {
        base.Initialize(config.WeaponConfig);

        _gunConfig = config;
        _anim = new(
            SpriteRenderer,
            _gunConfig.Sprites[0],
            _gunConfig.Sprites,
            _gunConfig.AnimDuration
        );
    }

    protected override void Release()
    {
        base.Release();
        AmmoStorage = null;
    }

    protected override void PerformAttack()
    {
        _anim.Activate();
        base.PerformAttack();
    }

    public override void StartReload()
    {
        if (AmmoStorage == null)
            return;

        if (!AmmoStorage.HasAmmo(ProjectileCode))
            return;

        base.StartReload();
    }

    protected override int GetReloadAmount(int missingAttacks) =>
        AmmoStorage.ConsumeAmmo(ProjectileCode, missingAttacks);
}