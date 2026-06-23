
using UnityEngine;
[System.Serializable]
public class AdvancedCombatController : CombatComponent
{
    [SerializeField] private Weapon[] weapons = new Weapon[2];
    [SerializeField] private Player player ;

    private int WeaponIndex = 1;

    public delegate void WeaponChanged(Sprite WeaponSprite = null , int WeaponInd = 0);

    public WeaponChanged OnWeaponChanged = delegate { };



    public void StartComponent()
    {
        weapons[0].enabled = true;
        weapons[1].enabled = true;

        weapons[1].ChangeEntity(player);
        weapons[0].ChangeEntity(player);
        ChangeWeapon();
    }

    public void ChangeWeapon()
    {
        WeaponIndex = WeaponIndex == 1 ? 0 : 1 ; 
        CurrentWeapon = weapons[WeaponIndex];

        OnWeaponChanged?.Invoke(CurrentWeapon.WeaponSprite , WeaponIndex);

    }

}
