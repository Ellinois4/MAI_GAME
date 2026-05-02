using Cinemachine;
using StarterAssets;
using TMPro;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] WeaponDefinition startingWeapon;
    [SerializeField] CinemachineVirtualCamera playerFollowCamera;
    [SerializeField] Camera weaponCamera;
    [SerializeField] GameObject zoomVignette;
    [SerializeField] TMP_Text ammoText;

    const string FireTrigger = "Shoot";

    WeaponDefinition equippedDefinition;
    Animator weaponAnimator;
    StarterAssetsInputs inputSource;
    FirstPersonController motionController;
    WeaponInstance equippedWeapon;
    ZoomHandler zoomHandler;
    float timeSinceLastShot;
    int loadedAmmo;

    void Awake()
    {
        inputSource = GetComponentInParent<StarterAssetsInputs>();
        motionController = GetComponentInParent<FirstPersonController>();
        weaponAnimator = GetComponent<Animator>();
        zoomHandler = new ZoomHandler(playerFollowCamera, weaponCamera, zoomVignette, motionController);
    }

    void Start()
    {
        EquipWeapon(startingWeapon);
        ModifyAmmo(equippedDefinition.ClipSize);
    }

    void Update()
    {
        ProcessFireInput();
        ProcessAimInput();
    }

    public void ModifyAmmo(int amount)
    {
        loadedAmmo += amount;

        if (loadedAmmo > equippedDefinition.ClipSize)
        {
            loadedAmmo = equippedDefinition.ClipSize;
        }

        ammoText.text = loadedAmmo.ToString("D2");
    }

    public void EquipWeapon(WeaponDefinition weaponDefinition)
    {
        if (equippedWeapon)
        {
            Destroy(equippedWeapon.gameObject);
        }

        WeaponInstance newWeapon = Instantiate(weaponDefinition.Prefab, transform).GetComponent<WeaponInstance>();
        equippedWeapon = newWeapon;
        equippedDefinition = weaponDefinition;
        ModifyAmmo(equippedDefinition.ClipSize);
    }

    void ProcessFireInput()
    {
        timeSinceLastShot += Time.deltaTime;

        if (!inputSource.shoot)
        {
            return;
        }

        if (timeSinceLastShot >= equippedDefinition.Cooldown && loadedAmmo > 0)
        {
            equippedWeapon.Fire(equippedDefinition);
            weaponAnimator.Play(FireTrigger, 0, 0f);
            timeSinceLastShot = 0f;
            ModifyAmmo(-1);
        }

        if (!equippedDefinition.Automatic)
        {
            inputSource.ShootInput(false);
        }
    }

    void ProcessAimInput()
    {
        zoomHandler.Apply(equippedDefinition, inputSource);
    }
}
