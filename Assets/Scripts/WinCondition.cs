using UnityEngine;

public class WinCondition : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            LevelManager.Instance.GoToNextLevel();
        }
    }
}
