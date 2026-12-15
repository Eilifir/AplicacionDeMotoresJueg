using UnityEngine;
using System.Collections;

public class Archer : Enemy
{
    [SerializeField] float dashDistance;
    [SerializeField] GameObject arrow;
    [SerializeField] Animator animator;
    private float dashCd = 5f;
    private bool canDash;

    
    protected override void Update()
    {
        base.Update();
        if(Vector2.Distance(transform.position, GameHandler.Instance.player.transform.position) < 2f && canDash)
        {
            BackwardDash();
            StartCoroutine(DashCd());
        }
        if(Mathf.Abs(rb.linearVelocity.x) > 0.01f)
        {
            animator.SetBool("moving", true);
        }
        else
        {
            animator.SetBool("moving", false);
        }
    }

    public void BackwardDash()
    {
        if(transform.localScale.x <0f)
        {
            this.GetComponent<Rigidbody2D>().AddForce(Vector2.left * 20f, ForceMode2D.Impulse);
        }
        else
        {
            this.GetComponent<Rigidbody2D>().AddForce(Vector2.left * -20f, ForceMode2D.Impulse);
        }
    }

    public override void Attack(Vector2 dir = default)
    {
        if (!canAttack) return;
        animator.SetBool("Attacking", true);
        base.Attack();
    }
    
    private IEnumerator DashCd()
    {
        canDash = false;
        yield return new WaitForSeconds(dashCd);
        canDash = true;
    }
    public void SpawnArrow()
    {
        GameObject arrowSpawned = Instantiate(arrow, transform.position, Quaternion.identity);
        arrowSpawned.GetComponent<Arrow>().SetTarget(player.transform);
        animator.SetBool("Attacking", false);

    }
}
