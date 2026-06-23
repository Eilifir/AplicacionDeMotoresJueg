
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.InputSystem;
/*-------------------------------------------------------*/
/* Este codigo tiene el deber de recibir datos de player */
/* y convertirlos en movimiento o su debida accion       */
/*                                                       */
/*  Persona a cagar a pedos si no anda: Fede             */
/*-------------------------------------------------------*/
[System.Serializable]

public class InputComponent
{
    private InputActionReference horizontal;
    private InputActionReference jump;
    private InputActionReference attackInput;
    private InputActionReference changeWeapon;
    private Player player;
    private Vector2 aimDir;
    private MovementComponent movementComp;
   
    private AdvancedCombatController Combat;

    public InputComponent(Player player, InputActions actions, MovementComponent movementComp , AdvancedCombatController _newCombat)
    {
    
        this.player = player;
        horizontal = actions.horizontal;
        jump = actions.jump;
        attackInput = actions.attackInput;
        changeWeapon = actions.changeWeapon;
        this.movementComp = movementComp;
        Combat = _newCombat;
    }
    
    public void GetInputs()
    {
        if(player.IsAttacking() == false)
        {
            // Modifique un poco la logica para que se pueda mover en el aire al saltar
            // Ezequiel Totaro
            Vector2 Movement = horizontal.action.ReadValue<Vector2>();

            Debug.Log(player.IsGrounded());
            if (/*player.IsGrounded()*/ true)
            {

                movementComp.Move(new Vector2(Movement.x ,0));
  
                

            }
            if (jump.action.WasPerformedThisFrame() && player.IsGrounded())
            {
                movementComp.Jump();
            }
            if (!player.IsGrounded()) 
            {
                movementComp.AddGravity(1.1f);
            }

        }
        if(attackInput.action.WasPerformedThisFrame())
        {
            aimDir = attackInput.action.ReadValue<Vector2>();
            Combat.ChangeDir(aimDir);
            player.Attack();
            
        }
        if(changeWeapon.action.WasPerformedThisFrame())
        {
            Combat.ChangeWeapon();
        }

    }
}
