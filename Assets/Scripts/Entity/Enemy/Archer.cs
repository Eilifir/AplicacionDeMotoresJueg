using UnityEngine;
using System.Collections;
/*---------------------------------------------------*/
/* Este codigo tiene que encargarse de controlar     */
/* todo lo relacionado con el Arquero                */
/* Deberes:                                          */
/*  -Atacar                                          */
/*  -Ataque especial (dash)                          */
/*  -Crear las flechas                               */
/*                                                   */
/* TPFinal - Federico Viel                           */
/*---------------------------------------------------*/
public class Archer : Enemy
{
    //---------------References---------------//
    [SerializeField] GameObject arrow;
    [SerializeField] Animator animator;
    //-------------Dash Variables-------------//
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashTriggerDistance = 2f;
    [SerializeField] private float dashCd = 5f;
    private bool canDash = true;
    private bool isDashing;
    //----------------Attack-----------------//
    private bool isShooting;
    
    protected override void Update()
    {
        if (isShooting || isDashing)
        {
            if (isShooting) StopHorizontal();
            UpdateAnimator();
            return;
        }
        base.Update();
        if (player != null)
        {
            if (canDash && Vector2.Distance(transform.position, player.transform.position) < dashTriggerDistance)
                StartCoroutine(BackwardDash());
        }
            UpdateAnimator();
    }

    public override void Attack(Vector2 dir = default)
    {
        if (!canAttack || isShooting) return;
        isShooting = true;
        moveComp.Move(new Vector2(Mathf.Sign(player.transform.position.x - transform.position.x), 0));
        StopHorizontal();
        animator.SetBool("Attacking", true);
        base.Attack();
    }
    
    private IEnumerator BackwardDash()
    {
        canDash = false;
        isDashing = true;
        float awayX = Mathf.Sign(transform.position.x - player.transform.position.x);
        Vector2 dir = new Vector2(awayX, 0);
        float timer = 0f;
        while (timer < dashDuration)
        {
            Vector2 origin = transform.position;
            if (boundDetection.IsWallAhead(origin, dir) || !boundDetection.IsGroundAhead(origin, dir))
                break;
            rb.linearVelocity = new Vector2(awayX * dashSpeed, rb.linearVelocity.y);
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        StopHorizontal();
        isDashing = false;
        yield return new WaitForSeconds(dashCd);
        canDash = true;
    }
    public void SpawnArrow()
    {
        GameObject arrowSpawned = Instantiate(arrow, transform.position, Quaternion.identity);
        arrowSpawned.GetComponent<Arrow>().SetTarget(player.transform);
        animator.SetBool("Attacking", false);
        isShooting = false;
        currentState = EnemyState.Chase;

    }
    private void StopHorizontal()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
    private void UpdateAnimator()
    {
        animator.SetBool("moving", Mathf.Abs(rb.linearVelocity.x) > 0.01f);
    }
}
