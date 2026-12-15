using UnityEngine;

public class EnemySpawner : Singleton<EnemySpawner>
{
    [SerializeField] private SerializableDictionary<EnemyCode, Enemy> _enemies;

    public static void SpawnEnemy(EnemyCode code, Vector2 position) =>
        Instance.LocalSpawnEnemy(code, position);

    private void LocalSpawnEnemy(EnemyCode code, Vector2 position)
    {
        if (!_enemies.Dictionary.ContainsKey(code))
            return;

        Instantiate(
            _enemies.Dictionary[code], 
            position, 
            Quaternion.identity
        );
    }
}