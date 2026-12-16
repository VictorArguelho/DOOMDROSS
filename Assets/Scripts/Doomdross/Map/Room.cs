using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Rendering.STP;

public class Room : MonoBehaviour
{
    private static GameObject _wallPrefab;
    private static GameObject WallPrefab => _wallPrefab ??= Resources.Load<GameObject>("Prefabs/Wall");

    private RoomConfig _config;
    private Door[] _doors;

    private bool _playerHasBeenEntered;
    private int _totalEnemies;
    private int _killedEnemies;

    public Vector2Int Position { get; private set; }
    public bool IsDoorsOpen { get; private set; }

    public event Action<Direction> OnPlayerExit;
    public event Action OnConclued;
    public event Action OnDoorsOpen;
    public event Action OnDoorsClose;

    public void Initialize(RoomConfig config, DirectionCode[] doors, Vector2Int position)
    {
        Position = position;
        CreateWalls(config.WallSprites);
        ConfigDoors(config.DoorOpenAnimation, doors);
        CreateGround(config.GroundSprites);

        _config = config;
    }

    public void PlayerEnter()
    {
        if (!_playerHasBeenEntered)
            PlayerEnterFirstTime();

        _playerHasBeenEntered = true;
    }

    private void PlayerEnterFirstTime()
    {
        var enemies = RoomEnemyFactory.SpawnEnemies(
            _config.Enemies,
            Position,
            _config.Difficulty
        );

        if (enemies == null || enemies == Array.Empty<Enemy>())
            return;

        _totalEnemies = enemies.Length;

        foreach (var enemy in enemies)
            enemy.OnDie += (enemyCode) => HandleEnemyDie();
    }

    private void HandleEnemyDie()
    {
        _killedEnemies++;

        if (_killedEnemies >= _totalEnemies)
        {
            OpenDoors();
            OnConclued?.Invoke();
        }
    }

    public void OpenDoors()
    {
        if (IsDoorsOpen)
            return;

        foreach (var door in _doors)
            door.Open();

        IsDoorsOpen = true;
        OnDoorsOpen?.Invoke();
    }

    public void CloseDoors()
    {
        if (!IsDoorsOpen)
            return;

        foreach (var door in _doors)
            door.Close();

        IsDoorsOpen = false;
        OnDoorsClose?.Invoke();
    }

    private void CreateWalls(Sprite[] sprites)
    {
        var walls = new GameObject("Walls").transform;
        walls.SetParent(transform);

        for (int y = -4; y <= 5; y++)
        {
            CreateWall(walls, sprites, -9, y);
            CreateWall(walls, sprites, 8, y);
        }

        for (int x = -8; x < 8; x++)
        {
            CreateWall(walls, sprites, x, -4);
            CreateWall(walls, sprites, x, 5);
        }
    }

    private void CreateWall(Transform parent, Sprite[] sprites, int x, int y)
    {
        var wall = Instantiate(WallPrefab, parent);
        wall.name = $"Wall_{x}_{y}";
        wall.transform.localPosition = transform.position + new Vector3(x, y, 0);

        var sr = wall.GetComponent<SpriteRenderer>();
        sr.sprite = sprites[UnityEngine.Random.Range(0, sprites.Length)];
    }

    private void ConfigDoors(Animation openAnimation, DirectionCode[] positions)
    {
        var doorsPositions = new Dictionary<string, DirectionCode>();

        foreach (var position in positions)
            doorsPositions.Add(Extensions.ToString(position), position);

        var doors = GetComponentsInChildren<Door>(true);

        var visibleDoors = new List<Door>();
        foreach (var door in doors)
        {
            if (doorsPositions.TryGetValue(door.name, out var direction))
            {
                door.gameObject.SetActive(true);
                door.Initialize(direction, openAnimation);
                door.OnPlayerEnter += (directionCode) => OnPlayerExit?.Invoke(directionCode.ToDirection());
                visibleDoors.Add(door);
            }
            else
                door.gameObject.SetActive(false);
        }

        _doors = visibleDoors.ToArray();
        IsDoorsOpen = false;
    }

    private void CreateGround(Sprite[] sprites)
    {
        var ground = new GameObject("Ground").transform;
        ground.SetParent(transform);

        for (int x = -8; x < 8; x++)
        {
            for (int y = -3; y < 5; y++)
            {
                var tile = new GameObject($"Ground_{x}_{y}");
                tile.transform.SetParent(ground);
                tile.transform.localPosition = transform.position + new Vector3(x, y, 0);

                var sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = sprites[UnityEngine.Random.Range(0, sprites.Length)];
                sr.sortingLayerName = "Room";
                sr.sortingOrder = -1;
            }
        }
    }
}