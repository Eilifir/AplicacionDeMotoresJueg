
using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private float HealtRestored;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<HealtComponent>().RestoreHealt(HealtRestored);
            Destroy(this.gameObject);
        }
    }
}
