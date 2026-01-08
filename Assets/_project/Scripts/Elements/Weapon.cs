using DG.Tweening;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameDirector gameDirector;
    public PlayerAnimator playerAnimator;
    public Bullet bulletPrefab;

    public Transform shootPosition;
    public float attackRate;
    public float shotgunAttackRate;

    private float _lastShootTime;

    public Light muzzleLight;
    public ParticleSystem muzzlePS;

    public WeaponType weaponType;

    public float shotgunSpread;

    public GameObject machinegunGameObject;
    public GameObject shotgunGameObject;

    private void Update()
    {
        if (gameDirector.gameState == GameState.GamePlay && Input.GetKeyDown(KeyCode.Alpha1)
            && weaponType != WeaponType.Machinegun)
        {
            weaponType = WeaponType.Machinegun;
            machinegunGameObject.SetActive(true);
            shotgunGameObject.SetActive(false);
            playerAnimator.ChangeAnimationState("ChangeWeapon");
        }
        else if (gameDirector.gameState == GameState.GamePlay && Input.GetKeyDown(KeyCode.Alpha2)
            && weaponType != WeaponType.Shotgun)
        {
            weaponType = WeaponType.Shotgun;
            machinegunGameObject.SetActive(false);
            shotgunGameObject.SetActive(true);
            playerAnimator.ChangeAnimationState("ChangeWeapon");
        }

        if (weaponType == WeaponType.Machinegun)
        {
            if (Input.GetMouseButton(0)
            && Time.time - _lastShootTime > attackRate
            && gameDirector.gameState == GameState.GamePlay)
            {
                Shoot(0);
            }
        }
        else if (weaponType == WeaponType.Shotgun)
        {
            if (Input.GetMouseButtonUp(0)
            && Time.time - _lastShootTime > shotgunAttackRate
            && gameDirector.gameState == GameState.GamePlay)
            {
                for (int i = 0; i < 10; i++)
                {
                    Shoot(shotgunSpread);
                }
            }
        }
    }

    private void Shoot(float spread)
    {
        var newBullet = Instantiate(bulletPrefab);
        newBullet.transform.position = shootPosition.position;
        newBullet.transform.LookAt(
            shootPosition.position + shootPosition.forward 
            + new Vector3(Random.Range(-spread,spread), Random.Range(-spread, spread), 0));
        _lastShootTime = Time.time;
        newBullet.StartBullet(gameDirector);

        gameDirector.audioManager.PlayGunShotAS();

        muzzleLight.DOKill();
        muzzleLight.intensity = 0;
        muzzleLight.DOIntensity(20,.05f).SetLoops(2, LoopType.Yoyo);

        muzzlePS.Play();
    }
}

public enum WeaponType
{
    Machinegun,
    Shotgun,
}