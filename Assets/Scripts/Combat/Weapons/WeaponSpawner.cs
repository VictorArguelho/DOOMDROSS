using UnityEngine;

public static class WeaponSpawner
{
    private static GameObject _gunPrefab;
    private static GameObject _meleePrefab;

    private static GameObject GunPrefab => _gunPrefab ??= Resources.Load<GameObject>("Prefabs/Gun");
    private static GameObject MeleePrefab => _meleePrefab ??= Resources.Load<GameObject>("Prefabs/Melee");

    public static Gun SpawnGun(GunConfig config, Vector2 position)
    {
        var gun = Object.Instantiate(
            GunPrefab,
            position,
            Quaternion.identity
        ).GetComponent<Gun>();

        gun.Initialize(config);
        return gun;
    }

    public static Melee SpawnMelee(MeleeConfig config, Vector2 position)
    {
        var melee = Object.Instantiate(
            MeleePrefab,
            position,
            Quaternion.identity
        ).GetComponent<Melee>();

        melee.Initialize(config);
        return melee;
    }
}