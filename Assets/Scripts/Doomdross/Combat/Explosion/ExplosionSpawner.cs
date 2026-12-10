using System;
using UnityEngine;

public class ExplosionSpawner : Singleton<ExplosionSpawner>
{
    [SerializeField] Animation _firstFloorExplosion;
    [SerializeField] Animation _secondFloorExplosion;
    [SerializeField] Animation _thirdFloorExplosion;

    public static event Action OnExplode;

    public static void SpawnExplosion(Vector2 position, TeamCode target) =>
        Instance.LocalSpawnExplosion(position, target);

    private void LocalSpawnExplosion(Vector2 position, TeamCode target)
    {
        var explosion = new GameObject("Explosion").AddComponent<Explosion>();
        explosion.transform.position = position;
        explosion.Initialize(
            GetAnimation(),
            target
        );
        OnExplode?.Invoke();
    }

    private Animation GetAnimation() =>
        MapManager.CurrentFloor switch
        {
            0 => _firstFloorExplosion,
            1 => _secondFloorExplosion,
            2 => _thirdFloorExplosion,
            _ => _firstFloorExplosion
        };
}