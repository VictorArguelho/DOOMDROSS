using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Gun : Weapon
{
    private GunConfig _gunConfig;
    private SimpleAnimator _anim;

    public AmmoStorage AmmoStorage { get; set; }
    public override Sprite DefaultSprite => _gunConfig.Animation.Frames[0];

    public void Initialize(GunConfig config)
    {
        base.Initialize(config.WeaponConfig);

        _gunConfig = config;
        _anim = gameObject.AddComponent<SimpleAnimator>();
        GetComponent<SpriteRenderer>().sprite = DefaultSprite;
    }

    protected override void Release()
    {
        base.Release();
        AmmoStorage = null;
    }

    protected override void PerformAttack()
    {
        _anim.ForcePlay(_gunConfig.Animation);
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