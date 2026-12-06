using UnityEngine;

public class Melee : Weapon
{
    private MeleeConfig _meleeConfig;

    public override Sprite DefaultSprite => _meleeConfig.Sprite;

    protected override void Update()
    {
        base.Update();

        if (IsHeld)
            SpriteRenderer.enabled = IsAbleToAttack;
        else
            SpriteRenderer.enabled = true;
    }

    public void Initialize(MeleeConfig config)
    {
        base.Initialize(config.WeaponConfig);

        _meleeConfig = config;

        SpriteRenderer.sprite = DefaultSprite;
    }

    protected override int GetReloadAmount(int missingAttacks) =>
        missingAttacks;
}