using UnityEngine;

public readonly struct CombatHUDData
{
    public readonly WeaponTypeCode MainWeaponType { get; }

    public readonly bool HasGun { get; }
    public readonly bool HasMelee { get; }

    public readonly Sprite MainWeaponSprite { get; }
    public readonly Sprite SecondaryWeaponSprite { get; }

    public readonly float MeleeDurabilityPercentage { get; }

    public readonly int GunCurrentMagazineAmmo { get; }
    public readonly int GunMagazineCapacity { get; }
    public readonly int GunReserveAmmo { get; }

    public readonly bool IsReloading { get; }
    public readonly float ReloadProgress { get; }

    public CombatHUDData(
        WeaponTypeCode mainWeaponType,

        bool hasGun,
        bool hasMelee,

        Sprite mainWeaponSprite,
        Sprite secondaryWeaponSprite,

        float meleeDurabilityPercentage,

        int gunCurrentMagazineAmmo,
        int gunMagazineCapacity,
        int gunReserveAmmo,

        bool isReloading,
        float reloadProgress
    )
    {
        MainWeaponType = mainWeaponType;

        HasGun = hasGun;
        HasMelee = hasMelee;

        MainWeaponSprite = mainWeaponSprite;
        SecondaryWeaponSprite = secondaryWeaponSprite;

        MeleeDurabilityPercentage = meleeDurabilityPercentage;

        GunCurrentMagazineAmmo = gunCurrentMagazineAmmo;
        GunMagazineCapacity = gunMagazineCapacity;
        GunReserveAmmo = gunReserveAmmo;

        IsReloading = isReloading;
        ReloadProgress = reloadProgress;
    }
}