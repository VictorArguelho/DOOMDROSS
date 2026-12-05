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

    private WeaponCode _selectedWeapon;
    private WeaponCode[] _weaponCodes;

    private void Awake()
    {
        InitializeDropdown();

        _dropdown.onValueChanged.AddListener(OnSelectionChanged);
        _confirmButton.onClick.AddListener(ConfirmSelection);
    }

    private void OnDestroy()
    {
        _dropdown.onValueChanged.RemoveListener(OnSelectionChanged);
        _confirmButton.onClick.RemoveListener(ConfirmSelection);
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
}