using UnityEngine;

public interface IProjectileEffect
{
    void OnEnvironmentCollision(Projectile projectile, Collider2D collision);

    void OnTargetCollision(Projectile projectile, Collider2D collision);
}