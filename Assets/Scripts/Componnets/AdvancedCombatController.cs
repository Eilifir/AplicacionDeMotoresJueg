
using UnityEngine;

public class AdvancedCombatController : CombatComponent
{
    [SerializeField] private Weapon[] weapons = new Weapon[2];
    [SerializeField] private Player player ;
    private void Start()
    {
        weapons[0].enabled = true;
        weapons[1].enabled = true;

        weapons[1].ChangeEntity(player);
        weapons[0].ChangeEntity(player);
        ChangeWeapon(1);
    }

    public void ChangeWeapon(int WeaponIndex)
    {
        CurrentWeapon = weapons[WeaponIndex];
    }

}
