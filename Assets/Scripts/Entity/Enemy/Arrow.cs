using UnityEngine;
//Este script simplemente es para saber hacia donde tiene que ir la flecha o projectil -Fede
public class Arrow : MonoBehaviour
{
    Transform target;
    Vector3 targetPos;
    [SerializeField] float speed;
    [SerializeField] float damage;

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
    }
    public void SetTarget(Transform traget)
    {
        this.target = traget;
        targetPos = target.position;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            //TODO: collision.gameObject.GetComponent<Player>().TakeDamage(damage);
        }
    }
}
