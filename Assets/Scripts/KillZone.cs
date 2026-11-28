using UnityEngine;

public class KillZone : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            EventManager<GameEvent>.Publish(GameEvent.PlayerDied, new PlayerDied());
        }
    }
}
