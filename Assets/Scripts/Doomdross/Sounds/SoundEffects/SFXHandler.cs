using UnityEngine;

public class SFXHandler : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        GlobalManager.OnLoadMenu += HandleLoadMenu;
        GlobalManager.OnLoadGame += HandleLoadGame;
    }

    private void HandleLoadMenu()
    {
        MenuManager.OnPlayButtonPressed += () => SFXManager.PlaySFX(SFXCode.ShotSniper);
        MenuManager.OnCameraStartMoving += () => SFXManager.PlaySFX(SFXCode.AirWoosh);
    }

    private void HandleLoadGame()
    {
        Player.Combat.OnHoldGun += HandleHoldWeapon;
        Player.Combat.OnHoldMelee += HandleHoldWeapon;

        Player.Combat.OnReleaseGun += HandleReleaseWeapon;
        Player.Combat.OnReleaseMelee += HandleReleaseWeapon;

        Player.Combat.OnReloadEnd += HandleReloadEnd;

        Player.Combat.OnAttack += HandleAttack;

        Player.Combat.OnSwitchWeapons += (code) =>
            SFXManager.PlaySFX(SFXCode.SwitchWeapon);

        MapManager.OnDoorsOpen += HandleDoors;
        MapManager.OnDoorsClose += HandleDoors;

        ExplosionSpawner.OnExplode += HandleExplosion;
    }

    private void HandleHoldWeapon(WeaponCode code)
    {
        switch (code)
        {
            case WeaponCode.Pistol:
                SFXManager.PlaySFX(SFXCode.HoldPistol);
                break;
            case WeaponCode.Magnum:
                SFXManager.PlaySFX(SFXCode.HoldMagnum);
                break;
            case WeaponCode.Uzi:
                SFXManager.PlaySFX(SFXCode.HoldUzi);
                break;
            case WeaponCode.Shotgun:
                SFXManager.PlaySFX(SFXCode.HoldShotgun);
                break;
            case WeaponCode.Ak47:
                SFXManager.PlaySFX(SFXCode.HoldAK47);
                break;
            case WeaponCode.Sniper:
                SFXManager.PlaySFX(SFXCode.HoldSniper);
                break;
            case WeaponCode.Minigun:
                SFXManager.PlaySFX(SFXCode.HoldMinigun);
                break;
            case WeaponCode.Bazuca:
                SFXManager.PlaySFX(SFXCode.HoldBazuca);
                break;

            case WeaponCode.Knife:
                SFXManager.PlaySFX(SFXCode.HoldKnife);
                break;
            case WeaponCode.Kunai:
                SFXManager.PlaySFX(SFXCode.HoldKunai);
                break;
            case WeaponCode.Rock:
                SFXManager.PlaySFX(SFXCode.HoldRock);
                break;
            case WeaponCode.Shuriken:
                SFXManager.PlaySFX(SFXCode.HoldShuriken);
                break;
            case WeaponCode.Chinelo:
                SFXManager.PlaySFX(SFXCode.HoldChinelo);
                break;
        }
    }

    private void HandleReleaseWeapon(WeaponCode code) =>
        SFXManager.PlaySFX(SFXCode.DropWeapon);

    private void HandleReloadEnd(WeaponCode code)
    {
        switch (code)
        {
            case WeaponCode.Pistol:
                SFXManager.PlaySFX(SFXCode.ReloadPistol);
                break;
            case WeaponCode.Magnum:
                SFXManager.PlaySFX(SFXCode.ReloadMagnum);
                break;
            case WeaponCode.Uzi:
                SFXManager.PlaySFX(SFXCode.ReloadUzi);
                break;
            case WeaponCode.Shotgun:
                SFXManager.PlaySFX(SFXCode.ReloadShotgun);
                break;
            case WeaponCode.Ak47:
                SFXManager.PlaySFX(SFXCode.ReloadAK47);
                break;
            case WeaponCode.Sniper:
                SFXManager.PlaySFX(SFXCode.ReloadSniper);
                break;
            case WeaponCode.Minigun:
                SFXManager.PlaySFX(SFXCode.ReloadMinigun);
                break;
            case WeaponCode.Bazuca:
                SFXManager.PlaySFX(SFXCode.ReloadBazuca);
                break;

            case WeaponCode.Knife:
                SFXManager.PlaySFX(SFXCode.ReloadKnife);
                break;
            case WeaponCode.Kunai:
                SFXManager.PlaySFX(SFXCode.ReloadKunai);
                break;
            case WeaponCode.Rock:
                SFXManager.PlaySFX(SFXCode.ReloadRock);
                break;
            case WeaponCode.Shuriken:
                SFXManager.PlaySFX(SFXCode.ReloadShuriken);
                break;
            case WeaponCode.Chinelo:
                SFXManager.PlaySFX(SFXCode.ReloadChinelo);
                break;
        }
    }

    private void HandleAttack(WeaponCode code)
    {
        switch (code)
        {
            case WeaponCode.Pistol:
                SFXManager.PlaySFX(SFXCode.ShotGun);
                break;
            case WeaponCode.Magnum:
                SFXManager.PlaySFX(SFXCode.ShotGun);
                break;
            case WeaponCode.Uzi:
                SFXManager.PlaySFX(SFXCode.ShotGun);
                break;
            case WeaponCode.Shotgun:
                SFXManager.PlaySFX(SFXCode.ShotShotgun);
                break;
            case WeaponCode.Ak47:
                SFXManager.PlaySFX(SFXCode.ShotGun);
                break;
            case WeaponCode.Sniper:
                SFXManager.PlaySFX(SFXCode.ShotSniper);
                break;
            case WeaponCode.Minigun:
                SFXManager.PlaySFX(SFXCode.ShotMinigun);
                break;
            case WeaponCode.Bazuca:
                SFXManager.PlaySFX(SFXCode.ShotBazuca);
                break;

            case WeaponCode.Knife:
                SFXManager.PlaySFX(SFXCode.AttackKnife);
                break;
            case WeaponCode.Kunai:
                SFXManager.PlaySFX(SFXCode.AttackKunai);
                break;
            case WeaponCode.Rock:
                SFXManager.PlaySFX(SFXCode.AttackRock);
                break;
            case WeaponCode.Shuriken:
                SFXManager.PlaySFX(SFXCode.AttackShuriken);
                break;
            case WeaponCode.Chinelo:
                SFXManager.PlaySFX(SFXCode.AttackChinelo);
                break;
        }
    }

    private void HandleDoors(Vector2Int roomPosition) =>
        SFXManager.PlaySFX(SFXCode.DoorsOpen);

    private void HandleExplosion() =>
        SFXManager.PlaySFX(SFXCode.Explosion);
}