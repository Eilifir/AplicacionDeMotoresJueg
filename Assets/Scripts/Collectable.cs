
using UnityEngine;

/*
 Clase base para hacer items agarrables 
TPFINAL Ezequiel Totaro
 
 */
public abstract class Collectable : MonoBehaviour
{
    public abstract void Collected(Player player);

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            Collected(other.gameObject.GetComponent<Player>());
        }
    }

}