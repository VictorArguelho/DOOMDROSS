using System;
using System.Linq;
using UnityEngine;

public class RoomEnemyFactory : Singleton<RoomEnemyFactory>
{
    private static readonly Vector2 ROOM_SIZE = new(18f, 10f);

    private static readonly float[,] ENEMY_COUNT_PROBABILITIES =
    {
        { 0.35f, 0.30f, 0.20f, 0.10f, 0.05f, 0.00f, 0.00f },
        { 0.15f, 0.25f, 0.25f, 0.15f, 0.10f, 0.05f, 0.05f },
        { 0.05f, 0.10f, 0.15f, 0.20f, 0.20f, 0.15f, 0.15f }
    };

    [SerializeField] private Vector2[] _spawnPositions;

    public static Enemy[] SpawnEnemies(EnemyCode[] enemies, Vector2Int room, int difficulty) =>
        Instance.LocalSpawnEnemies(enemies, room, difficulty);

    private Enemy[] LocalSpawnEnemies(EnemyCode[] enemies, Vector2Int room, int difficulty)
    {
        if (room == Vector2Int.zero)
            return Array.Empty<Enemy>();

        return SpawnEnemies(
            enemies,
            room * ROOM_SIZE,
            GetEnemyCount(difficulty)
        );
    }

    public static int GetEnemyCount(int difficulty)
    {
        difficulty = Mathf.Clamp(difficulty, 1, 3);

        float random = UnityEngine.Random.value;
        float accumulated = 0f;

        for (int i = 0; i < 7; i++)
        {
            accumulated += ENEMY_COUNT_PROBABILITIES[difficulty - 1, i];

            if (random <= accumulated)
                return i + 1;
        }

        return 7;
    }

    private Enemy[] SpawnEnemies(EnemyCode[] enemies, Vector2 roomAbsolutePosition, int count)
    {
        count = Mathf.Clamp(count, 0, _spawnPositions.Length);
        var spawnedPositions = new Vector2[count];
        var spawnedEnemies = new Enemy[count];

        for (int i = 0; i < count; i++)
        {
            if (
                SpawnEnemy(
                    GetRandomEnemy(enemies),
                    roomAbsolutePosition,
                    spawnedPositions,
                    out var spawnedPosition,
                    out var enemy
                )
            )
            {
                spawnedPositions[i] = spawnedPosition;
                spawnedEnemies[i] = enemy;
            }
        }

        return spawnedEnemies.Where(enemy => enemy != null).ToArray();
    }

    private bool SpawnEnemy(
        EnemyCode enemyCode, 
        Vector2 roomAbsolutePosition, 
        Vector2[] spawnedPositions, 
        out Vector2 spawnedPosition,
        out Enemy enemy
    )
    {
        spawnedPosition = Vector2.zero;
        enemy = null;

        if (!TryGetRandomSpawnPositionExcept(spawnedPositions, out spawnedPosition))
            return false;

        if (!EnemySpawner.SpawnEnemy(enemyCode, roomAbsolutePosition + spawnedPosition, out enemy))
            return false;

        return true;
    }

    private bool TryGetRandomSpawnPositionExcept(Vector2[] exceptPositions, out Vector2 position)
    {
        position = Vector2.zero;

        if (!_spawnPositions.Any(pos => !exceptPositions.Contains(pos)))
            return false;

        do
        {
            position = GetRandomSpawnPosition();
        } while (exceptPositions.Contains(position));

        return true;
    }

    private Vector2 GetRandomSpawnPosition() =>
        _spawnPositions[UnityEngine.Random.Range(0, _spawnPositions.Length)];

    private EnemyCode GetRandomEnemy(EnemyCode[] enemies) =>
        enemies[UnityEngine.Random.Range(0, enemies.Length)];
}