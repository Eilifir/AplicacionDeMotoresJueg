using System;
using UnityEngine;
/*---------------------------------------------*/
/* Este es el codigo que se encarga de todo el */
/* movimineto, tanto del jugador como del      */
/* enemigo                                     */
/* -Fede                                       */
/*---------------------------------------------*/
public class MovementComponent
{
    //-----------Reference----------//
    private Rigidbody2D rb;
    private Entity handEntity;
    private bool isFacingRight = true;


    public MovementComponent(Rigidbody2D rb, Entity entity) 
    {
	this.rb = rb;
	handEntity = entity; 
    }

    public void Move(Vector2 direction) 
    {
        
        rb.linearVelocity = new Vector2(direction.x* handEntity.Speed, rb.linearVelocity.y);
        if (direction.x > 0f && !isFacingRight)
            Flip();
        else if (direction.x < 0f && isFacingRight)
            Flip();
    }
    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = handEntity.transform.localScale;
        localScale.x *= -1;
        handEntity.transform.localScale = localScale;
    }
    public void Jump()
    {
        Debug.Log("test");
        rb.linearVelocity= new Vector2(rb.linearVelocity.x, handEntity.VerticalSpeed);
    }

    internal void CancelJump()
    {
        if (rb.linearVelocityY > 0f) { rb.linearVelocityY = rb.linearVelocityY / 2; }
    }
}