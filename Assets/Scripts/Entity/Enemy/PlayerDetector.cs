using UnityEngine;
/*----------------------------------------------*/
/* Este codigo todo lo que tiene que hacer es	*/
/* checkear si el jugador esta en rango,		*/
/* tiene un viejo sistema el cual se encargaba	*/
/* de ver si el enemigo tenia una pared entre	*/
/* el y el jugador, pero despues de algunos		*/
/* cambios quedo medio al dope, pero bueno		*/
/* mucho trabajo cambiarlo :P					*/
/* Persona a cagar a pedos si se rompe: Fede	*/
/*----------------------------------------------*/

public class PlayerDetector
{
	//---------------Variables------------//
    private float detectionRange;
    private Player player;
    private LayerMask playerLayer;
    private float attackRange;
	private LayerMask everythingExceptPlayer;

    #region Constructor
    public PlayerDetector(float detectionRange, Player player, LayerMask wallLayer, LayerMask playerLayer,   float attackRange)
    { 
		this.player = player;
		this.detectionRange = detectionRange;
		this.playerLayer = playerLayer;
		this.attackRange = attackRange;
		everythingExceptPlayer = ~playerLayer;		//el "~" significa invertir, que loco che
    }
    #endregion

    public bool IsPlayerInRange(Vector2 origin) 
    { 
	Collider2D[] hits = Physics2D.OverlapCircleAll(origin, detectionRange, playerLayer);
	foreach(Collider2D hit in hits)
	{
        RaycastHit2D rayHit = Physics2D.Linecast(origin, player.transform.position, everythingExceptPlayer);
		if(rayHit.collider == null)	
		{
			return true;
		}
	}
        return false;
    }
    public bool IsPlayerInAttackRange(Vector2 origin) 
    { 
		Collider2D[] hits = Physics2D.OverlapCircleAll(origin, attackRange, playerLayer);
		foreach(Collider2D hit in hits)
		{
        	RaycastHit2D rayHit = Physics2D.Linecast(origin, player.transform.position, everythingExceptPlayer);
			if(rayHit.collider == null)
			{
				return true;
			}
		}
        return false;
    }
}