using UnityEngine;

[CreateAssetMenu(fileName = "WeaponConfig", menuName = "Configs/WeaponConfig")]
public class WeaponConfig : ScriptableObject
{
    [Header("Config")]
    [SerializeField] private HoldableConfig _holdableConfig;
    [SerializeField] private ProjectileConfig _projectileConfig;
    [SerializeField] private WeaponTypeCode _weaponTypeCode;
    [SerializeField] private WeaponCode _weaponCode;

    [Header("Properties")]
    [SerializeField] private float _damage;
    [SerializeField] private float _fireRate;
    [SerializeField] private float _recoil;
    [SerializeField] private float _knockback;
    [SerializeField] private int _projectileSpeed;
    [SerializeField] private int _attacksCount;
    [SerializeField] private float _reloadCooldown;

    public HoldableConfig HoldableConfig => _holdableConfig;
    public ProjectileConfig ProjectileConfig => _projectileConfig;
    public WeaponTypeCode WeaponTypeCode => _weaponTypeCode;
    public WeaponCode WeaponCode => _weaponCode;

    public float Damage => _damage;
    public float FireRate => _fireRate;
    public float Recoil => _recoil;
    public float Knockback => _knockback;
    public int ProjectileSpeed => _projectileSpeed;
    public int AttacksCount => _attacksCount;
    public float ReloadCooldown => _reloadCooldown;
}