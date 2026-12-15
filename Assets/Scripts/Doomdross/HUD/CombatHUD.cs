using UnityEngine;

public class CombatHUD : MonoBehaviour
{
    private const float RELOAD_BAR_MAX_WIDTH = 8;

    [Header("Weapon Images")]
    [SerializeField] private SpriteRenderer _mainWeapon;
    [SerializeField] private SpriteRenderer _secondaryWeapon;

    [Header("No Weapon Texts")]
    [SerializeField] private GameObject _noGunMain;
    [SerializeField] private GameObject _noGunSecondary;
    [SerializeField] private GameObject _noMeleeMain;
    [SerializeField] private GameObject _noMeleeSecondary;

    [Header("Weapon Texts")]
    [SerializeField] private TextDrawer _ammoText;
    [SerializeField] private TextDrawer _storageText;
    [SerializeField] private TextDrawer _durabilityText;

    [Header("Icons")]
    [SerializeField] private GameObject _ammoIcon;
    [SerializeField] private GameObject _storageIcon;
    [SerializeField] private GameObject _durabilityIcon;

    [Header("ReloadBar")]
    [SerializeField] private GameObject _reloadBar;
    [SerializeField] private Transform _progressBar;

    private void Update()
    {
        var data = HUDDataProvider.GetCombatHUDData();

        _mainWeapon.sprite = data.MainWeaponSprite;
        _secondaryWeapon.sprite = data.SecondaryWeaponSprite;

        if (data.MainWeaponType == WeaponTypeCode.Gun)
            UpdateGunMain(data);

        if (data.MainWeaponType == WeaponTypeCode.Melee)
            UpdateMeleeMain(data);

        _reloadBar.gameObject.SetActive(data.IsReloading);

        if (data.IsReloading)
        {
            _progressBar.localScale = new Vector2(
                data.ReloadProgress * RELOAD_BAR_MAX_WIDTH,
                _progressBar.localScale.y
            );
        }
    }

    private void UpdateGunMain(CombatHUDData data)
    {
        ConfigWeaponsActivation(true, data);
        _ammoText.Text = $"{data.GunCurrentMagazineAmmo}/{data.GunMagazineCapacity}";
        _storageText.Text = data.GunReserveAmmo.ToString();
    }

    private void UpdateMeleeMain(CombatHUDData data)
    {
        ConfigWeaponsActivation(false, data);
        _durabilityText.Text = $"{Mathf.Floor(data.MeleeDurabilityPercentage * 100f)}%";
    }

    private void ConfigWeaponsActivation(bool isGun, CombatHUDData data)
    {
        _ammoText.gameObject.SetActive(isGun);
        _ammoIcon.SetActive(isGun);

        _storageText.gameObject.SetActive(isGun);
        _storageIcon.SetActive(isGun);

        _durabilityText.gameObject.SetActive(!isGun);
        _durabilityIcon.SetActive(!isGun);

        _noGunMain.SetActive(isGun && !data.HasGun);
        _noGunSecondary.SetActive(!isGun && !data.HasGun);

        _noMeleeMain.SetActive(!isGun && !data.HasMelee);
        _noMeleeSecondary.SetActive(isGun && !data.HasMelee);
    }
}