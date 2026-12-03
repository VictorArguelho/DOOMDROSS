using UnityEngine;

[CreateAssetMenu(fileName = "Melee", menuName = "Config/Melee")]
public class MeleeConfig : ScriptableObject
{
    [SerializeField] private WeaponConfig _weaponConfig;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private int _durability;
    [SerializeField] private float _restoreCooldown;

    public WeaponConfig WeaponConfig => _weaponConfig;
    public Sprite Sprite => _sprite;
    public int Durability => _durability;
    public float RestoreCooldown => _restoreCooldown;
}
