using System;

public static class ProjectileCodeExtensions
{
    public static bool TryParse(string value, out ProjectileCode projectileCode)
    {
        return Enum.TryParse(value, true, out projectileCode)
            && Enum.IsDefined(typeof(ProjectileCode), projectileCode);
    }
}