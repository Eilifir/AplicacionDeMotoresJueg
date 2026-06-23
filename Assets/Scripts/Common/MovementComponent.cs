using System;
using Unity.VisualScripting.FullSerializer;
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
        rb.linearVelocity = direction * handEntity.Speed;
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
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, 0f); //reset it to ensure same jump always

        //rb.linearVelocity = Vector2.up * handEntity.VerticalSpeed;
        rb.AddForce(Vector3.up * handEntity.VerticalSpeed, ForceMode2D.Force);
    }




    // Esto lo agrego Ezequiel Totaro
    public void AddGravity(float grav)
    {

        if (rb.linearVelocityY < 0f) grav *= 10;

        rb.AddForce(Vector3.down * grav, ForceMode2D.Force);
        Debug.Log(rb.linearVelocityY);
    }

}