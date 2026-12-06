using UnityEngine;

[CreateAssetMenu(fileName = "Gun", menuName = "Config/Gun")]
public class GunConfig : ScriptableObject
{
    [SerializeField] private WeaponConfig _weaponConfig;
    [SerializeField] Animation _animation;

    public WeaponConfig WeaponConfig => _weaponConfig;
    public Animation Animation => _animation;
}
