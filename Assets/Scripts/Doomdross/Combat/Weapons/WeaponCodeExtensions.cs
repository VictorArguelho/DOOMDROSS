using System;

public static class WeaponCodeExtensions
{
    public static bool TryParse(string value, out WeaponCode weaponCode)
    {
        return Enum.TryParse(value, true, out weaponCode)
            && Enum.IsDefined(typeof(WeaponCode), weaponCode);
    }

    public static WeaponTypeCode ToWeaponTypeCode(this WeaponCode weaponCode)
    {
        return weaponCode switch
        {
            WeaponCode.Pistol or
            WeaponCode.Uzi or
            WeaponCode.Ak47 or
            WeaponCode.Shotgun or
            WeaponCode.Magnum or
            WeaponCode.Sniper or
            WeaponCode.Bazuca or
            WeaponCode.Minigun => WeaponTypeCode.Gun,

            WeaponCode.Rock or
            WeaponCode.Knife or
            WeaponCode.Kunai or
            WeaponCode.Shuriken or
            WeaponCode.Chinelo => WeaponTypeCode.Melee,

            _ => throw new System.ArgumentOutOfRangeException(nameof(weaponCode))
        };
    }
}