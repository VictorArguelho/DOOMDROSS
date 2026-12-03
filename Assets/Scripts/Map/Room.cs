using System;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    private Door[] _doors;

    public bool IsDoorsOpen { get; private set; }

    public event Action<Direction> OnPlayerExit;
    public event Action OnDoorsOpen;
    public event Action OnDoorsClose;

    public void Initialize(RoomConfig config, DirectionCode[] doors)
    {
        SetWallsSprite(config.WallSprite);
        ConfigDoors(config.DoorOpenAnimation, doors);
        CreateGround(config.GroundSprites);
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

    private void SetWallsSprite(Sprite sprite)
    {
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>())
        {
            if (sr.transform.name == "Wall")
                sr.sprite = sprite;
        }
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
        var ground = new GameObject($"Ground").transform;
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
            }
        }
    }
}