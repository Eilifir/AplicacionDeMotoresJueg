using System;
using UnityEngine;
/*---------------------------------------------*/
/* Este es el codigo que se encarga de todo el */
/* movimineto, tanto del jugador como del      */
/* enemigo                                     */
/* -Fede                                       */
/*---------------------------------------------*/

[Serializable]
public class MovementComponent : IUpdatable
{
    //-----------Reference----------//
    private Rigidbody2D rb;
    private Entity handEntity;
    private bool isFacingRight = true;

    private float Deceleration = 25;
    private float Acceleration = 50;

    private float HorizontalVelocity = 0;
    public MovementComponent(Rigidbody2D rb, Entity entity) 
    {
	    this.rb = rb;
	    handEntity = entity;
        Deceleration = entity.Speed / 4;
        Acceleration = entity.Speed ;
    }

    public void Move(Vector2 direction) 
    {
        HorizontalVelocity += direction.x * Acceleration * Time.deltaTime;

        HorizontalVelocity = Mathf.Clamp(HorizontalVelocity, -handEntity.Speed, handEntity.Speed);

        TryFLip(direction.x);
    }
    public void Move(float direction)
    {

        if (handEntity.IsAttacking()) return;

        float ExtraFriction = handEntity.IsGrounded() ? (Deceleration + Deceleration) : 0;
        HorizontalVelocity = Mathf.MoveTowards(HorizontalVelocity, 0, (Deceleration  + ExtraFriction)* Time.deltaTime);

        HorizontalVelocity += direction * Acceleration * Time.deltaTime;

        HorizontalVelocity = Mathf.Clamp(HorizontalVelocity, -handEntity.Speed, handEntity.Speed);
        TryFLip(direction);
    }

    private void TryFLip(float dir)
    {
        if (dir > 0f && !isFacingRight)
            Flip();
        else if (dir < 0f && isFacingRight)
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
        if (handEntity.IsGrounded())
        rb.linearVelocity= new Vector2(rb.linearVelocity.x, handEntity.VerticalSpeed);
    }

    internal void CancelJump()
    {
        if (rb.linearVelocityY > 0f) { rb.linearVelocityY = rb.linearVelocityY / 2; }
    }

    public void Update()
    {
        rb.linearVelocity = new Vector2(HorizontalVelocity, rb.linearVelocity.y);

    }
}