using System.Collections.Generic;
using UnityEngine;

public class AmmoStorage : MonoBehaviour
{
    private readonly Dictionary<ProjectileCode, int> _storage = new();

    public bool HasAmmo(ProjectileCode projectile) =>
        GetAmmoAvailable(projectile) > 0;

    public int GetAmmoAvailable(ProjectileCode projectile) =>
        _storage.TryGetValue(projectile, out var amount) ? amount : 0;

    public void AddAmmo(ProjectileCode projectile, int amount)
    {
        if (amount <= 0)
            return;

        if (!_storage.ContainsKey(projectile))
            _storage.Add(projectile, amount);
        else
            _storage[projectile] += amount;
    }

    public int ConsumeAmmo(ProjectileCode projectile, int amount)
    {
        if (amount <= 0)
            return 0;

        var available = GetAmmoAvailable(projectile);
        var removed = Mathf.Min(available, amount);

        _storage[projectile] = available - removed;

        return removed;
    }
}