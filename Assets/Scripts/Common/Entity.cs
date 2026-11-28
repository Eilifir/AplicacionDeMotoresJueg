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
    //[SerializeField] private float damageCd;
 
    [SerializeField] protected float verticalSpeed;

    [SerializeField]protected bool canAttack = true;

    protected MovementComponent moveComp;
    protected CombatComponent combatComp;
    protected HealtComponent healthComp;

    public float Speed => speed;
    public float VerticalSpeed => verticalSpeed;

    protected virtual void OnRecievedDamage(float RemainingLife)
    {
        if (RemainingLife <= 0) Die();
    }

    public virtual void Die() 
    {
	//do later with an Ienumerator the animations
 	Destroy(gameObject);
    }

    public virtual void Attack() 
    {
	    //do later the animations with an Ienumerator
 	    //TODO: combatComp.TryAttack();
    }


}