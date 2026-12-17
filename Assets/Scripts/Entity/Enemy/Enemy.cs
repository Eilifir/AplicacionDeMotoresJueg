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
/* TPFinal - Federico Viel                           */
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
    [SerializeField] private float boundsRayDistance;
    [SerializeField] private float playerDetectionRange;
    [SerializeField] private float edgeOffset;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] protected LayerMask playerLayer;
    //-----------------References--------------------//
    protected Rigidbody2D rb;
    private Vector2 patrolDirection = Vector2.right;
    [SerializeField]protected PlayerDetector playerDetector;
    protected Player player;
    protected BoundsDetector boundDetection;

    protected void Start() 
    {
        player = GameHandler.Instance.GetPlayer();
        rb = GetComponent<Rigidbody2D>();
        healthComp = GetComponent<HealtComponent>();
	    moveComp = new MovementComponent(rb, this);
	    boundDetection = new BoundsDetector(boundsRayDistance, groundLayer, edgeOffset, wallLayer);
        playerDetector = new PlayerDetector(playerDetectionRange, player, wallLayer, groundLayer, playerLayer, attackRange);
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
            new Vector2(0, rb.linearVelocity.y);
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
        if (!playerDetector.IsPlayerInRange(origin))
        {
            currentState = EnemyState.Patrol;
            return;
        }
        if (playerDetector.IsPlayerInAttackRange(origin) && canAttack)
        {
            currentState = EnemyState.Attack;
            return;
        }
        float dirX = Mathf.Sign(player.transform.position.x - origin.x);
        Vector2 directionToPlayer = new Vector2 (dirX, 0);
        if (boundDetection.IsWallAhead(origin, directionToPlayer) || !boundDetection.IsGroundAhead(origin, directionToPlayer))
        {
            rb.linearVelocity = new Vector2 (0, rb.linearVelocity.y);
            return;
        }
       	moveComp.Move(directionToPlayer);
    }
    private IEnumerator EnemyAttackCd()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCdTimer);
        canAttack = true;
        currentState = EnemyState.Chase;
    }

}