using System.Collections;
using UnityEngine;

/*
 Este es el trigger que cambia de nivel cuando llega el player
TPFINAL Ezequiel Totaro
 
 */
public class WinCondition : MonoBehaviour
{
    [SerializeField] Animator _animator;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(winanim());
        }
    }


    private IEnumerator winanim()
    {

        _animator.SetTrigger("Won");

        yield return new WaitForSeconds(1.0f);
        EventManager<GameEvent>.Publish(GameEvent.LevelWon, new LevelWon());
    }
}
