using UnityEngine;

[CreateAssetMenu(fileName = "Gun", menuName = "Config/Gun")]
public class GunConfig : ScriptableObject
{
    [SerializeField] private WeaponConfig _weaponConfig;
    [SerializeField] private Sprite[] _sprites;
    [SerializeField] private float _animDuration;

    public WeaponConfig WeaponConfig => _weaponConfig;
    public Sprite[] Sprites => _sprites;
    public float AnimDuration => _animDuration;
}
