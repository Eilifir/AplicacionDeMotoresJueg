using UnityEngine;


public abstract class CombatComponent : MonoBehaviour {

    protected Weapon CurrentWeapon;
    public void TryAttack()
    {
        CurrentWeapon.CastAttack();
    }
}
