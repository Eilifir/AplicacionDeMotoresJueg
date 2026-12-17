using UnityEngine;
using System.Collections;

/*---------------------------------------------------*/
/* Este codigo tiene que encargarse de controlar     */
/* todo lo relacionado con el charger                */
/* Deberes:                                          */
/*  -Atacar                                          */
/*  -Ataque especial (carga)                         */
/*                                                   */
/* TPFinal - Federico Viel                           */
/*---------------------------------------------------*/
public class Charger : Enemy
{
    //-----------------Variables-----------------//
    [SerializeField] private float chargeSpeed;
    [SerializeField] private float chargeWindUpTime;
    private Vector2 targetPos;

    public override void Attack(Vector2 dir = default)
    {
        Debug.Log("Called attack");
        if(canAttack)
        { 
            StartCoroutine(ChargeWindup());
            base.Attack();
        }
    }
    private IEnumerator ChargeWindup()
    {
        //Here we should put the animation of "!"
        yield return new WaitForSeconds(chargeWindUpTime);
        Vector2 origin = transform.position;
        if (!playerDetector.IsPlayerInAttackRange(origin))
        {
            currentState = EnemyState.Patrol;
            yield break;
        }
        else
        {
            targetPos = new Vector2(player.transform.position.x, transform.position.y);
            StartCoroutine(Charge());
        }
    }
    private IEnumerator Charge()
    {
        while (Vector3.Distance(targetPos, transform.position) > 0.05f)
        {
            transform.position = (Vector3)Vector2.MoveTowards(transform.position, targetPos, chargeSpeed * Time.deltaTime);
            yield return null;
        }
        yield break;
    }
}
