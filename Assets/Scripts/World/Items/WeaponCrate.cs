using UnityEngine;

public class WeaponCrate : WorldItem
{
    [SerializeField] WeaponDefinition weaponSO;

    protected override void Apply(WeaponController weaponController)
    {
        weaponController.EquipWeapon(weaponSO);
    }
}
