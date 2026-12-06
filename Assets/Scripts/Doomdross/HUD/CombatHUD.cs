using UnityEngine;

public class CombatHUD : MonoBehaviour
{
    private const float RELOAD_BAR_MAX_WIDTH = 8;

    [SerializeField] private SpriteRenderer _mainWeapon;
    [SerializeField] private SpriteRenderer _secondaryWeapon;

    [SerializeField] private TextDrawer _ammoText;
    [SerializeField] private TextDrawer _storageText;
    [SerializeField] private TextDrawer _durabilityText;

    [SerializeField] private GameObject _ammoIcon;
    [SerializeField] private GameObject _storageIcon;
    [SerializeField] private GameObject _durabilityIcon;

    [SerializeField] private GameObject _reloadBar;
    [SerializeField] private Transform _progressBar;

    private void Update()
    {
        var data = HUDDataProvider.GetCombatHUDData();

        _mainWeapon.sprite = data.MainWeaponSprite;
        _secondaryWeapon.sprite = data.SecondaryWeaponSprite;

        if (data.MainWeaponType == WeaponTypeCode.Gun)
            UpdateGun(data);

        if (data.MainWeaponType == WeaponTypeCode.Melee)
            UpdateMelee(data);

        _reloadBar.gameObject.SetActive(data.IsReloading);

        if (data.IsReloading)
        {
            _progressBar.localScale = new Vector2(
                data.ReloadProgress * RELOAD_BAR_MAX_WIDTH,
                _progressBar.localScale.y
            );
        }
    }

    private void UpdateGun(CombatHUDData data)
    {
        ConfigActivation(true);
        _ammoText.Text = $"{data.GunCurrentMagazineAmmo}/{data.GunMagazineCapacity}";
        _storageText.Text = data.GunReserveAmmo.ToString();
    }

    private void UpdateMelee(CombatHUDData data)
    {
        ConfigActivation(false);
        _durabilityText.Text = $"{Mathf.Floor(data.MeleeDurabilityPercentage * 100f)}%";
    }

    private void ConfigActivation(bool isGun)
    {
        _ammoText.gameObject.SetActive(isGun);
        _ammoIcon.SetActive(isGun);

        _storageText.gameObject.SetActive(isGun);
        _storageIcon.SetActive(isGun);

        _durabilityText.gameObject.SetActive(!isGun);
        _durabilityIcon.SetActive(!isGun);
    }
}