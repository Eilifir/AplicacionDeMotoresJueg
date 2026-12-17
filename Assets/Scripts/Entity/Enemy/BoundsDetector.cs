using UnityEngine;
/*------------------------------------------------*/
/* El deber de este codigo es determinar si hay   */
/* una pared enfrente o si se acaba el suelo      */
/*                                                */
/* Persona a cagar a pedos si se rompe algo: Fede */
/*------------------------------------------------*/
public class BoundsDetector
{
    //-----------Variables-----------//
    private float rayDistance;
    private LayerMask groundLayer;
    private LayerMask wallLayer;
    private float edgeOffset;

    #region Constructor
    public BoundsDetector(float rayDistance, LayerMask groundLayer, float edgeOffset, LayerMask wallLayer) 
    { 
	this.rayDistance = rayDistance;
	this.groundLayer = groundLayer;
	this.edgeOffset = edgeOffset;
	this.wallLayer = wallLayer;
    }
    #endregion

    public bool IsWallAhead(Vector2 origin, Vector2 direction)
    {
        Debug.DrawRay(origin, direction * rayDistance, Color.red);
        RaycastHit2D hit = Physics2D.Raycast(origin, direction, rayDistance, wallLayer);
    	return hit.collider != null;
    }
    public bool IsGroundAhead(Vector2 origin, Vector2 direction)
    {
    	Vector2 edgeOrigin = origin + direction * edgeOffset;
        Debug.DrawRay(edgeOrigin, Vector2.down * rayDistance, Color.green);
        RaycastHit2D hit = Physics2D.Raycast(edgeOrigin, Vector2.down, rayDistance, groundLayer);
    	return hit.collider != null;
    }
}