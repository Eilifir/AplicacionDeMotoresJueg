using UnityEngine;
using System.Collections;
public class Swordsman : Enemy
{
    [SerializeField] private float specialAttackCooldown;
    [SerializeField] private float timeBetweenHits;
    [SerializeField] private float hitboxOffset;
    [SerializeField] private Vector2 hitboxSize;

    public override void Attack()
    {
        if(canAttack)
            StartCoroutine(DoubleAttack());
    }

    private IEnumerator DoubleAttack()
    {
        Hit();
        yield return new WaitForSeconds(timeBetweenHits);
        Hit();
    }
    public void Hit()
    {
        Vector3 hitbox = new Vector3(transform.position.x + Mathf.Clamp(transform.localScale.x, -1, 1)*hitboxOffset, transform.position.y, 0);
        //Set animation
        Collider2D[] hits = Physics2D.OverlapBoxAll(hitbox, hitboxSize, 0, playerLayer);
        foreach (Collider2D hit in hits)
        {
            if(hit.gameObject.CompareTag("Player"))
            {
                hit.gameObject.GetComponent<HealtComponent>().TakeDamage(damage);
            }
        }
    }
}