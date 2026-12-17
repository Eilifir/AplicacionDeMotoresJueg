
using UnityEngine;

/*
 Clase base de colision que detecta contra que choca 
 y que hacer en cada caso.

TPFINAL Ezequiel Totaro
 
 */


public class CombatCollision : MonoBehaviour
{
    public Weapon _parentWeapon;
    protected bool _fromPlayer;

    protected Proyectile arrow;

    public virtual void Inittialize(Weapon _weapon , bool fromWho , float TimeAlive = 10.0f, Vector2 Size = default, Proyectile ArrowToDestroy = null)
    {
        _parentWeapon = _weapon;
        
        _fromPlayer = fromWho;


        // Esto del time -0.5 es un valor arbitrario mio para tenr colisiones que no se destruyan

        if (TimeAlive != -5.0f) Destroy(this.gameObject, TimeAlive);
        arrow = ArrowToDestroy;
        print(Size);
        if (Size  != default)
        {
            GetComponent<BoxCollider2D>().size = Size;
        }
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
        if (!arrow) return;
        if (!_fromPlayer && collision.gameObject.CompareTag("Enemy")) return;
        else if (_fromPlayer && collision.gameObject.CompareTag("Player")) return;
        if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
        {
             damageable.TakeDamage(_parentWeapon.Damage);
            if (_parentWeapon.type == Weapon.WeaponType.RANGED)
            {
                arrow.Obliterate();
            }
        }
        else if (collision.gameObject.CompareTag("Ground")) arrow.Obliterate();
    }
}
