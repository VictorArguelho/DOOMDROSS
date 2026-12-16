using UnityEngine;

public class EnemySpawner : Singleton<EnemySpawner>
{
    [SerializeField] private SerializableDictionary<EnemyCode, Enemy> _enemies;

    public static bool SpawnEnemy(EnemyCode code, Vector2 position, out Enemy enemy) =>
        Instance.LocalSpawnEnemy(code, position, out enemy);

    private bool LocalSpawnEnemy(EnemyCode code, Vector2 position, out Enemy enemy)
    {
        enemy = null;

        if (!_enemies.Dictionary.ContainsKey(code))
            return false;

        enemy = Instantiate(
            _enemies.Dictionary[code], 
            position, 
            Quaternion.identity
        );

        return true;
    }
}