using UnityEngine;

public static class HUDDataProvider
{
    private static Player Player => Player.Instance;
    private static PlayerCombat Combat => Player.Combat;

    public static CombatHUDData GetCombatHUDData()
    {
        var mainWeaponType = Combat.CurrentMainWeaponType;

        var mainIsGun = mainWeaponType == WeaponTypeCode.Gun;
        var mainIsMelee = mainWeaponType == WeaponTypeCode.Melee;

        var gun = Combat.CurrentGun;
        var melee = Combat.CurrentMelee;

        var gunIsNull = gun == null;
        var meleeIsNull = melee == null;

        var isMainGunValid = mainIsGun && !gunIsNull;
        var isMainMeleeValid = mainIsMelee && !meleeIsNull;

        var gunSprite = gunIsNull ? null : gun.DefaultSprite;
        var meleeSprite = meleeIsNull ? null: melee.DefaultSprite;

        Sprite mainWeaponSprite = mainIsGun ? gunSprite : meleeSprite;
        Sprite secondaryWeaponSprite = mainIsGun ? meleeSprite : gunSprite;

        return new(
            mainWeaponType,

            Combat.CurrentGun != null,
            Combat.CurrentMelee != null,

            mainWeaponSprite,
            secondaryWeaponSprite,

            isMainMeleeValid && melee.AttackCapacity > 0 ? (float)melee.AttacksLeft / melee.AttackCapacity : 0f,

            isMainGunValid ? gun.AttacksLeft : 0,
            isMainGunValid ? gun.AttackCapacity : 0,
            Combat.GetWeaponAmmoAvailable(),

            Combat.IsReloading,
            Combat.ReloadProgress
        );
    }
}