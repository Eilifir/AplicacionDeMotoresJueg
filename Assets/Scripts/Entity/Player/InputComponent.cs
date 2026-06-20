using System;
using Unity.VisualScripting.FullSerializer;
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
   
    private CombatComponent Combat;

    public InputComponent(Player player, InputActions actions, MovementComponent movementComp , CombatComponent _newCombat)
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
            if (player.IsGrounded())
            {
                float dir = (int)horizontal.action.ReadValue<Vector2>().x;
                movementComp.Move(horizontal.action.ReadValue<Vector2>());
                if (!Combat)
                {
                    Debug.Log("No hay combate");
                    return;
                }
                Combat.ChangeDir(dir);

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
