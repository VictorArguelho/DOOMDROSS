using UnityEngine;

public class PiercingEffect : IProjectileEffect
{
    public void OnEnvironmentCollision(Projectile projectile, Collider2D collision) { }

    public void OnTargetCollision(Projectile projectile, Collider2D collision) =>
        projectile.PreventDestruction();
}