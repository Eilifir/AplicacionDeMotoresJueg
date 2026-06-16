using UnityEngine;
using System.Collections;
/*---------------------------------------------*/
/* Este es el codigo que tiene todo lo que     */
/* haya en comun entre player y enemy, asi no  */
/* repetimos todo 2 veces                      */
/*                                             */
/* -Fede                                       */
/*---------------------------------------------*/
public abstract class Entity : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] private float damageCd;
 
    [SerializeField] protected float verticalSpeed;
    bool canTakeDamage = true;
    protected bool canAttack = true;

    protected MovementComponent moveComp;
    protected CombatComponent combatComp;
    protected HealtComponent healthComp;

    public float Speed => speed;
    public float VerticalSpeed => verticalSpeed;

    public virtual void TakeDamage(float damageTaken) 
    { 
	if(canTakeDamage)
	{
        healthComp.TakeDamage(damageTaken);
		StartCoroutine(CdCountdown());
	}
    }
    public virtual void Die() 
    {
	//do later with an Ienumerator the animations
 	Destroy(gameObject);
    }

    public virtual void Attack() 
    {
        StartCoroutine(AttackCd());
	    //do later the animations with an Ienumerator
 	    //TODO: combatComp.TryAttack();
    }

    private IEnumerator CdCountdown() 
    { 
	canTakeDamage = false;
	yield return new WaitForSeconds(damageCd);
	canTakeDamage = true;
    }
    private IEnumerator AttackCd()
    {
        // Del cd se encargarian las armas, Lo desactivo ahora por que tira errores
        canAttack = false;
        yield return null; // new WaitForSeconds(attackCdTimer);
        canAttack = true;
    }
}