using System;
using UnityEngine;

[RequireComponent(typeof(AmmoStorage))]
public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private GunConfig _defaultGun;
    [SerializeField] private MeleeConfig _defaultMelee;

    [SerializeField] private Holder _gunHolder;
    [SerializeField] private Holder _meleeHolder;

    private AmmoStorage _storage;

    public WeaponTypeCode CurrentMainWeaponType { get; private set; }
    public WeaponCode CurrentGunCode { get; private set; }
    public WeaponCode CurrentMeleeCode { get; private set; }
    public Gun CurrentGun { get; private set; }
    public Melee CurrentMelee { get; private set; }

    public Weapon MainWeapon => CurrentMainWeaponType == WeaponTypeCode.Gun ? CurrentGun : CurrentMelee;

    public bool IsHoldingMainWeapon => MainWeapon != null;

    public bool IsReloading => IsHoldingMainWeapon && MainWeapon.IsReloading;
    public float ReloadProgress => IsHoldingMainWeapon ? MainWeapon.ReloadProgress : 0f;

    public event Action<WeaponTypeCode> OnSwitchWeapons;

    public event Action<WeaponCode> OnHoldGun;
    public event Action<WeaponCode> OnHoldMelee;

    public event Action<WeaponCode> OnReleaseGun;
    public event Action<WeaponCode> OnReleaseMelee;

    public event Action<Direction, float> OnRecoil;
    public event Action<WeaponCode> OnAttack;
    public event Action<WeaponCode> OnReloadStart;
    public event Action<WeaponCode> OnReloadEnd;

    public event Action<ProjectileCode, int> OnGainAmmo;

    private void Awake()
    {
        _storage = GetComponent<AmmoStorage>();
    }

    private void Start()
    {
        GiveStartWeapons();
    }

    public void SetHoldDirection(Direction direction)
    {
        GetMainHolder().Direction = direction;
    }

    public void TryAttack()
    {
        if (HasMainWeapon(out var weapon))
            weapon.TryAttack();
    }

    public void Reload()
    {
        if (HasMainWeapon(out var weapon))
            weapon.StartReload();
    }

    public bool TryReleaseWeapon() =>
        GetMainHolder().TryRelease();

    public void SwitchWeapons()
    {
        if (CurrentMainWeaponType == WeaponTypeCode.Gun)
            CurrentMainWeaponType = WeaponTypeCode.Melee;
        else if (CurrentMainWeaponType == WeaponTypeCode.Melee)
            CurrentMainWeaponType = WeaponTypeCode.Gun;

        SetMain();
        OnSwitchWeapons?.Invoke(CurrentMainWeaponType);
    }

    public int GetWeaponAmmoAvailable()
    {
        if (HasMainWeapon(out var weapon))
            return GetAmmoAvailable(weapon.ProjectileCode);
        return 0;
    }

    public int GetAmmoAvailable(ProjectileCode projectile) =>
        _storage.GetAmmoAvailable(projectile);

    public void AddAmmo(ProjectileCode projectile, int amount)
    {
        _storage.AddAmmo(projectile, amount);
        OnGainAmmo?.Invoke(projectile, amount);
    }

    private bool HasMainWeapon(out Weapon weapon)
    {
        weapon = null;

        var held = GetMainHolder().HeldItem;

        return held != null && held.TryGetComponent(out weapon);
    }

    private Holder GetMainHolder()
    {
        if (CurrentMainWeaponType == WeaponTypeCode.Gun)
            return _gunHolder;
        else
            return _meleeHolder;
    }

    private void SetMain()
    {
        if (CurrentMainWeaponType == WeaponTypeCode.Gun)
        {
            _gunHolder.gameObject.SetActive(true);
            _meleeHolder.gameObject.SetActive(false);
        }

        if (CurrentMainWeaponType == WeaponTypeCode.Melee)
        {
            _gunHolder.gameObject.SetActive(false);
            _meleeHolder.gameObject.SetActive(true);
        }
    }

    private void GiveStartWeapons()
    {
        CurrentMainWeaponType = WeaponTypeCode.Gun;
        HoldWeapon(WeaponSpawner.SpawnGun(_defaultGun, new Vector2(999f, 999f)));

        CurrentMainWeaponType = WeaponTypeCode.Melee;
        HoldWeapon(WeaponSpawner.SpawnMelee(_defaultMelee, new Vector2(999f, 999f)));

        CurrentMainWeaponType = WeaponTypeCode.Gun;
        SetMain();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var obj = collision.gameObject;

        if (obj.CompareTag("Weapon"))
        {
            if (obj.TryGetComponent<Weapon>(out var weapon))
                HoldWeapon(weapon);
        }
    }

    private void HoldWeapon(Weapon weapon)
    {
        if (weapon.TryGetComponent<Gun>(out var gun) && CurrentMainWeaponType == WeaponTypeCode.Gun)
            if (_gunHolder.TryHold(gun))
                ConfigHold(gun, WeaponTypeCode.Gun);

        if (weapon.TryGetComponent<Melee>(out var melee) && CurrentMainWeaponType == WeaponTypeCode.Melee)
            if (_meleeHolder.TryHold(melee))
                ConfigHold(melee, WeaponTypeCode.Melee);
    }

    private void ConfigHold(Weapon weapon, WeaponTypeCode weaponType)
    {
        weapon.OnRecoil += HandleRecoil;
        weapon.OnAttack += HandleAttack;
        weapon.OnReloadStart += HandleReloadStart;
        weapon.OnReloadEnd += HandleReloadEnd;

        weapon.OnRelease += HandleRelease;

        weapon.Target = TeamCode.Enemy;

        if (weaponType == WeaponTypeCode.Gun)
        {
            CurrentGunCode = weapon.WeaponCode;
            CurrentGun = weapon.GetComponent<Gun>();
            weapon.GetComponent<Gun>().AmmoStorage = _storage;
            OnHoldGun?.Invoke(weapon.WeaponCode);
        }
            

        if (weaponType == WeaponTypeCode.Melee)
        {
            CurrentMeleeCode = weapon.WeaponCode;
            CurrentMelee = weapon.GetComponent<Melee>();
            OnHoldMelee?.Invoke(weapon.WeaponCode);
        }   
    }

    private void HandleRelease(Holder holder, Holdable holdable)
    {
        if (holdable.TryGetComponent<Weapon>(out var weapon))
        {
            weapon.OnRelease -= HandleRelease;

            weapon.OnRecoil -= HandleRecoil;
            weapon.OnAttack -= HandleAttack;
            weapon.OnReloadStart -= HandleReloadStart;
            weapon.OnReloadEnd -= HandleReloadEnd;

            weapon.Target = TeamCode.None;

            if (weapon.TryGetComponent<Gun>(out var gun))
            {
                gun.AmmoStorage = null;
                OnReleaseGun?.Invoke(gun.WeaponCode);
                CurrentGunCode = WeaponCode.None;
                CurrentGun = null;
            }

            if (weapon.TryGetComponent<Melee>(out var melee))
            {
                OnReleaseMelee?.Invoke(melee.WeaponCode);
                CurrentMeleeCode = WeaponCode.None;
                CurrentMelee = null;
            }
        }
    }

    private void HandleRecoil(Direction direction, float force) =>
    OnRecoil?.Invoke(direction, force);

    private void HandleAttack(WeaponCode weaponCode) =>
        OnAttack?.Invoke(weaponCode);

    private void HandleReloadStart(WeaponCode weaponCode) =>
        OnReloadStart?.Invoke(weaponCode);

    private void HandleReloadEnd(WeaponCode weaponCode) =>
        OnReloadEnd?.Invoke(weaponCode);
}