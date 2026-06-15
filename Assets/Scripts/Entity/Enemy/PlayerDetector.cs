using UnityEngine;
public class PlayerDetector
{
	//---------------Variables------------//
    private float detectionRange;
    private Player player;
    private LayerMask wallLayer;
    private LayerMask playerLayer;
    private float attackRange;

    #region Constructor
    public PlayerDetector(float detectionRange, Player player, LayerMask wallLayer, LayerMask playerLayer, float attackRange)
    { 
	this.player = player;
	this.detectionRange = detectionRange;
	this.playerLayer = playerLayer;
	this.attackRange = attackRange;
    }
    #endregion

    public bool IsPlayerInRange(Vector2 origin) 
    { 
	Collider2D[] hits = Physics2D.OverlapCircleAll(origin, detectionRange, playerLayer);
	foreach(Collider2D hit in hits)
	{
        RaycastHit2D rayHit = Physics2D.Linecast(origin, player.transform.position, wallLayer);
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
        	RaycastHit2D rayHit = Physics2D.Linecast(origin, player.transform.position, wallLayer);
			if(rayHit.collider == null)
			{
				return true;
			}
		}
        return false;
    }
}