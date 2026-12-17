using UnityEngine;
using System.Collections;
/*---------------------------------------------*/
/* Este es el codigo que tiene todo lo que     */
/* haya en comun entre player y enemy, asi no  */
/* repetimos todo 2 veces                      */
/*                                             */
/* TPFinal - Federico Viel                     */
/*---------------------------------------------*/
public abstract class Entity : MonoBehaviour
{
    #region Variables and references
    //--------------------Variables--------------------//
    [SerializeField] protected float speed;
    [SerializeField] protected float verticalSpeed;
    [SerializeField] protected bool canAttack = true;
    [SerializeField] private Transform groundCheck;
    public float Speed => speed;
    public float VerticalSpeed => verticalSpeed;
    //-------------------Referencias-------------------//
    [SerializeField] protected MovementComponent moveComp;
    protected CombatComponent combatComp;
    protected HealtComponent healthComp; 
    #endregion

    protected virtual void OnRecievedDamage(float RemainingLife)
    {
        if (RemainingLife <= 0) Die();
    }

    public virtual void Die() 
    {
	//do later with an Ienumerator the animations
 	Destroy(gameObject);
    }

    public abstract void Attack(Vector2 direction = default);

    public bool IsGrounded()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(groundCheck.position, 0.15f);
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject.CompareTag("Ground")) return true;
            else if (hit.gameObject.CompareTag("Enemy")) return true;
        }
        return false;
    }
    public bool IsAttacking()
    {
        if (!canAttack) { return true; }
        return false;
    }
}