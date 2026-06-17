using UnityEngine;
using UnityEngine.InputSystem;
/*-------------------------------------------------------*/
/* Este codigo tiene el deber de recibir datos de player */
/* y convertirlos en movimiento o su debida accion       */
/*                                                       */
/*  Persona a cagar a pedos si no anda: Fede             */
/*-------------------------------------------------------*/

public class InputComponent
{
    private InputActionReference horizontal;
    private InputActionReference jump;
    private InputActionReference attackInput;
    private InputActionReference changeWeapon;
    private Player player;
    private Vector2 aimDir;
    private MovementComponent movementComp;

    public InputComponent(Player player, InputActions actions, MovementComponent movementComp)
    {
    
        this.player = player;
        horizontal = actions.horizontal;
        jump = actions.jump;
        attackInput = actions.attackInput;
        changeWeapon = actions.changeWeapon;
        this.movementComp = movementComp;
    }
    
    public void GetInputs()
    {
        if(player.IsAttacking() == false)
        {
            if (player.IsGrounded())
            {
                movementComp.Move(horizontal.action.ReadValue<Vector2>());
            }
            if (jump.action.WasPerformedThisFrame() && player.IsGrounded())
            {
                movementComp.Jump();
            }

        }
        if(attackInput.action.WasPerformedThisFrame())
        {
            player.Attack();
        }
        if(changeWeapon.action.WasPerformedThisFrame())
        {
            //TODO: change weapon.
        }
    }
}
