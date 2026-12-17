using UnityEngine;

/*----------------------------------------------*/
/* Este codigo todo lo que tiene que hacer es	*/
/* checkear si el jugador esta en rango,		*/
/* tiene un viejo sistema el cual se encargaba	*/
/* de ver si el enemigo tenia una pared entre	*/
/* el y el jugador, pero despues de algunos		*/
/* cambios quedo medio al dope, pero bueno		*/
/* mucho trabajo cambiarlo :P					*/
/* TPFinal - Federico Viel                      */
/*----------------------------------------------*/

public class PlayerDetector
{
	//---------------Variables------------//
    private float detectionRange;
    private Player player;
    private LayerMask groundLayer;
    private float attackRange;
	private LayerMask wallLayer;
    private LayerMask playerLayer;

    #region Constructor
    public PlayerDetector(float detectionRange, Player player, LayerMask wallLayer, LayerMask groundLayer, LayerMask playerLayer,   float attackRange)
    { 
		this.player = player;
		this.detectionRange = detectionRange;
		this.groundLayer = groundLayer;
		this.wallLayer = wallLayer;
		this.attackRange = attackRange;
        this.playerLayer = playerLayer;
    }
    #endregion

    public bool IsPlayerInRange(Vector2 origin) 
    {
        if (player == null) player = GameHandler.Instance.player;

		Collider2D[] hits = Physics2D.OverlapCircleAll(origin, detectionRange, playerLayer);
		foreach(Collider2D hit in hits)
		{
			RaycastHit2D rayHit = Physics2D.Linecast(origin, player.transform.position, wallLayer);
			if (rayHit.collider == null)
			{
                RaycastHit2D rayHit2 = Physics2D.Linecast(origin, player.transform.position, groundLayer);
				if(rayHit2.collider == null)
				{
                    return true;
                }
                
			}
		}
        return false;
    }
    public bool IsPlayerInAttackRange(Vector2 origin) 
    {
        if (player == null) player = GameHandler.Instance.player;

        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, attackRange, playerLayer);
		foreach(Collider2D hit in hits)
		{
        	RaycastHit2D rayHit = Physics2D.Linecast(origin, player.transform.position, wallLayer);
			if(rayHit.collider == null)
			{
                RaycastHit2D rayHit2 = Physics2D.Linecast(origin, player.transform.position, groundLayer);
                if (rayHit2.collider == null)
                {
                    return true;
                }
            }
		}
        return false;
    }

}