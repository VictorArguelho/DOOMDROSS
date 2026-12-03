using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponTester : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Player _player;

    [Header("Weapons")]
    [SerializeField] private GunConfig[] _guns;
    [SerializeField] private MeleeConfig[] _melees;

    [Header("Selection")]
    [SerializeField] private TMP_Dropdown _dropdown;
    [SerializeField] private Button _confirmButton;

    [Header("UI")]
    [SerializeField] private TMP_Text _ammoText;
    [SerializeField] private GameObject _reloadBarBackground;
    [SerializeField] private Image _reloadBarFill;

    private WeaponCode _selectedWeapon;
    private WeaponCode[] _weaponCodes;

    private RectTransform _reloadBarFillRect;
    private float _reloadBarWidth;

    private void Awake()
    {
        InitializeDropdown();

        _dropdown.onValueChanged.AddListener(OnSelectionChanged);
        _confirmButton.onClick.AddListener(ConfirmSelection);

        _reloadBarFillRect = _reloadBarFill.rectTransform;
        _reloadBarWidth = _reloadBarFillRect.sizeDelta.x;

        SetReloadBar(false);
    }

    private void OnDestroy()
    {
        _dropdown.onValueChanged.RemoveListener(OnSelectionChanged);
        _confirmButton.onClick.RemoveListener(ConfirmSelection);
    }

    private void Update()
    {
        UpdateWeaponUI();
    }

    private void InitializeDropdown()
    {
        _weaponCodes = Enum.GetValues(typeof(WeaponCode))
            .Cast<WeaponCode>()
            .ToArray();

        var options = _weaponCodes
            .Select(code => code.ToString())
            .ToList();

        _dropdown.ClearOptions();
        _dropdown.AddOptions(options);

        OnSelectionChanged(_dropdown.value);
    }

    private void OnSelectionChanged(int index)
    {
        if (index < 0 || index >= _weaponCodes.Length)
            return;

        _selectedWeapon = _weaponCodes[index];
    }

    private void ConfirmSelection()
    {
        foreach (var gun in _guns)
        {
            if (gun == null || gun.WeaponConfig == null)
                continue;

            if (gun.WeaponConfig.WeaponCode != _selectedWeapon)
                continue;

            WeaponSpawner.SpawnGun(gun, transform.position);
            return;
        }

        foreach (var melee in _melees)
        {
            if (melee == null || melee.WeaponConfig == null)
                continue;

            if (melee.WeaponConfig.WeaponCode != _selectedWeapon)
                continue;

            WeaponSpawner.SpawnMelee(melee, transform.position);
            return;
        }

        Debug.LogWarning($"WeaponConfig não encontrada: {_selectedWeapon}");
    }

    private void UpdateWeaponUI()
    {
        var weapon = _player.CurrentWeapon;

        if (weapon == null)
        {
            _ammoText.text = "--";
            SetReloadBar(false);
            return;
        }

        UpdateAmmoText(weapon);
        UpdateReloadBar(weapon);
    }

    private void UpdateAmmoText(Weapon weapon)
    {
        if (weapon is Gun gun)
        {
            int currentAmmo = weapon.AttacksLeft;
            int magazineSize = weapon.AttackCapacity;

            int totalAmmo = gun.AmmoStorage != null
                ? gun.AmmoStorage.GetAmmoAvailable(weapon.ProjectileCode)
                : 0;

            _ammoText.text = $"{currentAmmo}/{magazineSize}  {totalAmmo}";
        }
        else if (weapon is Melee)
        {
            float durability = (float)weapon.AttacksLeft / weapon.AttackCapacity;
            int percentage = Mathf.RoundToInt(durability * 100f);

            _ammoText.text = $"{percentage}%";
        }
    }

    private void UpdateReloadBar(Weapon weapon)
    {
        bool isReloading = weapon.IsReloading;

        SetReloadBar(isReloading);

        if (!isReloading)
            return;

        var size = _reloadBarFillRect.sizeDelta;
        size.x = _reloadBarWidth * weapon.ReloadProgress;

        _reloadBarFillRect.sizeDelta = size;
    }

    private void SetReloadBar(bool active)
    {
        _reloadBarBackground.SetActive(active);
        _reloadBarFill.gameObject.SetActive(active);
    }
}