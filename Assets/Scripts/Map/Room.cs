using System.Linq;
using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private RoomConfig _config;
    [SerializeField] private DirectionCode[] _doors;

    [ContextMenu("Initialize Room")]
    public void InitializeRoom() =>
        Initialize(_config, _doors);

    public void Initialize(RoomConfig config, DirectionCode[] doors)
    {
        SetWallsSprite(config.WallSprite);
        ConfigDoors(doors);
        SetDoorsSprite(config.DoorSprite);
        CreateGround(config.GroundSprites);
    }

    private void SetWallsSprite(Sprite sprite)
    {
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>())
        {
            if (sr.transform.name == "Wall")
                sr.sprite = sprite;
        }
    }

    private void ConfigDoors(DirectionCode[] positions)
    {
        var stringPositions = positions.Select(dir => dir.DirectionCodeToString()).ToArray();
        var doors = transform.Find("Doors")
            .GetComponentsInChildren<Transform>(true)
            .Where(t => t != transform.Find("Doors"));

        foreach (var door in doors)
            door.gameObject.SetActive(
                stringPositions.Contains(door.name));
    }

    private void SetDoorsSprite(Sprite sprite)
    {
        var doors = transform.Find("Doors").GetComponentsInChildren<SpriteRenderer>();
        foreach (var sr in doors)
            sr.sprite = sprite;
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
                sr.sprite = sprites[Random.Range(0, sprites.Length)];
            }
        }
    }
}
