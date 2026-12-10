using UnityEngine;

public class ExplosionEffect : IProjectileEffect
{
    public void OnEnvironmentCollision(Projectile projectile, Collider2D collision) =>
        Explode(projectile);

    public void OnTargetCollision(Projectile projectile, Collider2D collision) =>
        Explode(projectile);

    private void Explode(Projectile projectile) =>
        ExplosionSpawner.SpawnExplosion(
            projectile.transform.position, 
            projectile.GetData().Target
        );
}