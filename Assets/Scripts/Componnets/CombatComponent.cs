using UnityEngine;


public abstract class CombatComponent {

    protected Weapon CurrentWeapon;
    public void TryAttack()
    {
        CurrentWeapon.CastAttack();
    }
}
