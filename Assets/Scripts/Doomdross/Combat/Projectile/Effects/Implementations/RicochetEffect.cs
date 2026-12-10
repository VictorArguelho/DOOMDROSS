using UnityEngine;

public class RicochetEffect : IProjectileEffect
{
    private const int RICOCHET_COUNT = 5;

    private int _ricochets = 0;

    public void OnEnvironmentCollision(Projectile projectile, Collider2D collision)
    {
        if (Ricochet(projectile, collision))
            projectile.PreventDestruction();
    }

    public void OnTargetCollision(Projectile projectile, Collider2D collision) { }

    private bool Ricochet(Projectile projectile, Collider2D collision)
    {
        if (_ricochets >= RICOCHET_COUNT)
            return false;

        projectile.Reflect(
            Utils.GetCollisionNormal(collision, projectile.transform)
        );

        _ricochets++;

        return true;
    }
}