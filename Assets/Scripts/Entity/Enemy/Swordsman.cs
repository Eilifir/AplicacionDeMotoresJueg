using UnityEngine;
using System.Collections;
/*---------------------------------------------------*/
/* Este codigo tiene que encargarse de controlar     */
/* todo lo relacionado con el Espadachin             */
/* Deberes:                                          */
/*  -Atacar                                          */
/*  -Ataque especial (doble ataque)                  */
/*                                                   */
/* TPFinal - Federico Viel                           */
/*---------------------------------------------------*/
public class Swordsman : Enemy
{
    [SerializeField] private float specialAttackCooldown;
    [SerializeField] private float timeBetweenHits;
    [SerializeField] private float hitboxOffset;
    [SerializeField] private Vector2 hitboxSize;
    [SerializeField] private Animator animator;
    private bool switchAttack = false;
    private bool attackAnimationFinished;
    private bool performingCombo = false;

    protected override void Update()
    {
        base.Update();
        if (Mathf.Abs(rb.linearVelocity.x) > 0.01f)
        {
            animator.SetBool("moving", true);
        }
        else
        {
            animator.SetBool("moving", false);
        }
    }
    public override void Attack(Vector2 dir = default)
    {
        if (!canAttack || performingCombo)
            return;
        StartCoroutine(DoubleAttack());
    }

    private IEnumerator DoubleAttack()
    {
        performingCombo = true;
        base.Attack();
        yield return PlayAttackAndWait();
        yield return new WaitForSeconds(timeBetweenHits);
        yield return PlayAttackAndWait();
        performingCombo = false;
        currentState = EnemyState.Patrol;
    }
    public void Hit()
    {
        float direction = Mathf.Sign(transform.localScale.x);
        Vector2 hitbox = new Vector2(transform.position.x + direction * hitboxOffset, transform.position.y);
        Collider2D[] hits = Physics2D.OverlapBoxAll(hitbox, hitboxSize, 0, playerLayer);
        foreach (Collider2D hit in hits)
        {
            if(hit.gameObject.CompareTag("Player"))
            {
                if (hit.TryGetComponent<IDamageable>(out IDamageable damageable))
                    damageable.TakeDamage(damage);
            }
        }
    }
    private IEnumerator PlayAttackAndWait()
    {
        attackAnimationFinished = false;
        switchAttack = !switchAttack;
        animator.SetBool("Attack1or2", switchAttack);
        animator.SetBool("Attacking", true);
        yield return new WaitUntil(() => attackAnimationFinished);
        yield return null;

    }
    public void TurnOffAttackAnimation()
    {
        animator.SetBool("Attacking", false);
        attackAnimationFinished = true;
    }
    #region Debug
    private Vector2 GetHitbox()
    {
        float direction = Mathf.Sign(transform.localScale.x);
        Vector2 hitbox = new Vector2(transform.position.x + direction * hitboxOffset, transform.position.y);
        return hitbox;
    }
    private void OnDrawGizmosSelected()
    {
        Vector2 hitboxPos = GetHitbox();
        Gizmos.DrawWireCube(hitboxPos, hitboxSize);
    }
    #endregion
}