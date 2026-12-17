using System.Collections;
using UnityEngine;

//TPFinal - Nahuel Méndez 
public class BrandTrap : MonoBehaviour
{
    [SerializeField] private float damage;
    
    [Header("BrandTrap timers")]
    [SerializeField] private float activationDelay; // cuanto tarda en prender la trampa.
    [SerializeField] private float activeTime; // cuanto tiempo permanece activa la trampa, despues de activarse.
    private Animator anim;
    private SpriteRenderer spriteRend;
    private bool triggered; // Cuando se activa la trampa.
    private bool active; // Cuando la trampa esta activa y puede hacer daño al player.

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
         
            if (!triggered)
            StartCoroutine(ActivateBrandTrap());
        if (active)
            if(collision.TryGetComponent<IDamageable>(out IDamageable damageable))
                damageable.TakeDamage(damage);
    }
    private IEnumerator ActivateBrandTrap()
    {
        // Ponemos el sprite rojo para notificar al jugador.
        triggered = true;
        spriteRend.color = Color.red; 

        //Esperar el delay, activar la trampa, activar la animación, devolver el color a la normalidad.
        yield return new WaitForSeconds(activationDelay);
        spriteRend.color = Color.white; // El sprite vuelve a su color original.
        active = true;
        anim.SetBool("activado",true);

        //Espera hasta x segundos, desactiva la trampa y reinicia las variables y el animator.
        yield return new WaitForSeconds(activeTime);
        active = false;
        triggered = false;
        anim.SetBool("activado", false);
    }
}
