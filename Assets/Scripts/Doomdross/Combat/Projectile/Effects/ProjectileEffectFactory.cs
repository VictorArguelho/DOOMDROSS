using System;

public static class ProjectileEffectFactory
{
    public static IProjectileEffect Create(ProjectileEffectCode code)
    {
        return code switch
        {
            ProjectileEffectCode.Division => new DivisionEffect(),
            ProjectileEffectCode.Explosion => new ExplosionEffect(),
            ProjectileEffectCode.Piercing => new PiercingEffect(),
            ProjectileEffectCode.Ricochet => new RicochetEffect(),
            _ => throw new ArgumentOutOfRangeException(
                nameof(code),
                code,
                "Projectile effect not implemented."
            )
        };
    }
}