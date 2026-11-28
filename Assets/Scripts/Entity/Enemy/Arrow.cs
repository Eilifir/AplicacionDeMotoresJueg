using UnityEngine;
//Este script simplemente es para saber hacia donde tiene que ir la flecha o projectil -Fede
public class Arrow : MonoBehaviour
{
    Transform target;
    Vector3 targetPos;
    [SerializeField] float speed;
    [SerializeField] float damage;
    bool flipped = false;

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, targetPos) < 0.01f) Destroy(gameObject);
        if (transform.position.x - targetPos.x > 0 && flipped == false)
        {
            transform.localScale *= -1f;
            flipped = true;
        }
    }
    public void SetTarget(Transform traget)
    {
        this.target = traget;
        targetPos = target.position;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            if(collision.TryGetComponent<IDamageable>(out IDamageable damageable))
                damageable.TakeDamage(damage);
        }
    }
}
