using NUnit.Framework;
using UnityEngine;

public class AdvancedCombatController : CombatComponent
{
    [SerializeField] private Weapon[] weapons = new Weapon[2];
    
    public void ChangeWeapon(int WeaponIndex)
    {
        CurrentWeapon = weapons[WeaponIndex];
    }

}
