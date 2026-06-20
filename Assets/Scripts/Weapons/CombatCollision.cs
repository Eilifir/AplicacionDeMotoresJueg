
using UnityEngine;

public class CombatCollision : MonoBehaviour
{
    public Weapon _parentWeapon;
    private bool _fromPlayer;



    public void Inittialize(Weapon _weapon , bool fromWho , float TimeAlive = 10.0f)
    {
       // _parentWeapon = _weapon;
        print(fromWho);
        _fromPlayer = fromWho;
        Destroy(this.gameObject, TimeAlive);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        print("hola");
        // Medio rara la logica pero se chequea si es del jugador y collisiona con el jugador se cancela
        // Lo mismo por si es que viene de un enemigo y le pega a otro enemigo
        if (!_fromPlayer && collision.gameObject.CompareTag("Enemy")) return;
        else if (_fromPlayer && collision.gameObject.CompareTag("Player")) return;

        collision.gameObject.GetComponent<Entity>().TakeDamage(_parentWeapon.Damage);

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
 
        print("hola");
        if (!_fromPlayer && collision.gameObject.CompareTag("Enemy")) return;
        else if (_fromPlayer && collision.gameObject.CompareTag("Player")) return;

        collision.gameObject.GetComponent<Entity>().TakeDamage(_parentWeapon.Damage);
    }

}
