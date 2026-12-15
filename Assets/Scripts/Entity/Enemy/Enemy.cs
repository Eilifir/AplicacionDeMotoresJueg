using UnityEngine;
using System.Collections;

/*---------------------------------------------------*/
/* Este codigo tiene que encargarse de controlar     */
/* todo lo relacionado con el enemigo base, es decir */
/* funciona como el "Player" pero para los enemigos. */
/* Deberes:                                          */
/*  -Cambiar de estado                               */
/*  -Accionar cada estado (tipo que ataque en ataque */
/*   pesiga en chase, y patrulle en patrol)          */
/*                                                   */
/* Persona a cagar a pedos si falla: Fede            */
/*---------------------------------------------------*/
public class Enemy : Entity
{
    //-------------------States----------------------//
    protected enum EnemyState { Patrol, Chase, Attack }
    [SerializeField]protected EnemyState currentState;
    //-------------Variables for tuning--------------//
    [SerializeField] private float attackRange;
    [SerializeField] private float attackCooldown;
    [SerializeField] protected float damage;
    [SerializeField] private float attackCdTimer = 2;
    [SerializeField] private float rayDistance;         //Bound detector
    [SerializeField] private float detectionRange;      //Player detector
    [SerializeField] private float edgeOffset;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] protected LayerMask playerLayer;
    //-----------------References--------------------//
    protected Rigidbody2D rb;
    private Vector2 patrolDirection = Vector2.right;
    [SerializeField]protected PlayerDetector playerDetector;
    protected Player player;
    BoundsDetector boundDetection;

    protected void Start() 
    {

        healthComp = GetComponent<HealtComponent>();
        rb = GetComponent<Rigidbody2D>();
	    moveComp = new MovementComponent(rb, this);
	    boundDetection = new BoundsDetector(rayDistance, groundLayer, edgeOffset, wallLayer);
    	player = GameHandler.Instance.GetPlayer();
    	playerDetector = new PlayerDetector(detectionRange, player, wallLayer, groundLayer, playerLayer, attackRange);
        healthComp.OnEntityDamaged += OnRecievedDamage;


    }
    protected virtual void Update()
    {
    Vector2 origin = transform.position;
    if (playerDetector.IsPlayerInRange(origin) && currentState != EnemyState.Attack)
        	currentState = EnemyState.Chase;
    else if (!playerDetector.IsPlayerInRange(origin))
    {
        currentState = EnemyState.Patrol;
    }
    
    switch (currentState)
    	{
        	case EnemyState.Patrol: Patrol(); break;
        	case EnemyState.Chase: Chase(); break;
        	case EnemyState.Attack: Attack(); break;
    	}

    }

    public override void Attack(Vector2 dir = default)
    {
        if (canAttack)
        {
            StartCoroutine(EnemyAttackCd());
        }
    }

    public override void Die()
    {
	base.Die();
    }
    private void Patrol()
    {
    	Vector2 origin = transform.position;
    
    	if(boundDetection.IsWallAhead(origin, patrolDirection) || !boundDetection.IsGroundAhead(origin, patrolDirection))
    	{
            patrolDirection = -patrolDirection;
    	}
       	moveComp.Move(patrolDirection);
    }
    private void Chase()
    {
    	Vector2 origin = transform.position;
    	Vector2 directionToPlayer = new Vector2 (player.transform.position.x - origin.x, origin.y);
	    directionToPlayer = directionToPlayer.normalized;
   	    if(!playerDetector.IsPlayerInRange(origin))
   	    {
       	    currentState = EnemyState.Patrol;
           	return;
       	}
       	if(playerDetector.IsPlayerInAttackRange(origin) && canAttack)
       	{
           	currentState = EnemyState.Attack;
           	return;
       	}
       	moveComp.Move(directionToPlayer);
    	//transform.localScale = new Vector3(Mathf.Sign(directionToPlayer.x), transform.localScale.y, transform.localScale.z);  This was used for flipping but i think it's better to move to moveComponent
    }
    private IEnumerator EnemyAttackCd()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCdTimer);
        canAttack = true;
    }

}