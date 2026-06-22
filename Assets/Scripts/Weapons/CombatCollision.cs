
using UnityEngine;
using UnityEngine.Rendering;

public class CombatCollision : MonoBehaviour
{
    public Weapon _parentWeapon;
    private bool _fromPlayer;

    private Proyectile arrow;
    public void Inittialize(Weapon _weapon , bool fromWho , float TimeAlive = 10.0f , Proyectile ArrowToDestroy = null)
    {
        _parentWeapon = _weapon;
        
        _fromPlayer = fromWho;
        Destroy(this.gameObject, TimeAlive);
        arrow = ArrowToDestroy;
    }
    
    
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (!_fromPlayer && collision.gameObject.CompareTag("Enemy")) return;
        else if (_fromPlayer && collision.gameObject.CompareTag("Player")) return;
        if (_parentWeapon.type == Weapon.WeaponType.RANGED)
        {
             arrow.Obliterate();
        }

    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (!_fromPlayer && collision.gameObject.CompareTag("Enemy")) return;
        else if (_fromPlayer && collision.gameObject.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent<HealtComponent>(out HealtComponent HealComp))
        {
            
             HealComp.TakeDamage(_parentWeapon.Damage);
            if (_parentWeapon.type == Weapon.WeaponType.RANGED)
            {
                arrow.Obliterate();
            }
        }
        
  
 
    }



}
