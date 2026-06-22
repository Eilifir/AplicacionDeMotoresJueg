using UnityEngine;

public class EnemyDamage : MonoBehaviour // El jugador va a recibir daño cada vez que lo toque
{
    [SerializeField] private float damage;
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag ("Player"))
            collision.GetComponent<HealtComponent>().TakeDamage(damage);
    }
}