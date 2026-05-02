using UnityEngine;

public class AmmoCrate : WorldItem
{
    [SerializeField] int ammoAmount = 100;

    protected override void Apply(WeaponController weaponController)
    {
        weaponController.ModifyAmmo(ammoAmount);
    }
}
