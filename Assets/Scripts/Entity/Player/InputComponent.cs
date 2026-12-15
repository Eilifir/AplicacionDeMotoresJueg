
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
[System.Serializable]

public class InputComponent : IUpdatable
{
    private InputActionReference horizontal , jump , attackInput , changeWeapon ;

    public delegate void HorizontalInput(float direction);
    public delegate void DirectionInput(Vector2 direction);
    public delegate void Jump();

    public delegate void ToggleWeapon();

    public HorizontalInput OnMovement = delegate { };
    public DirectionInput OnAttack = delegate { };

    public event Jump OnJump;
    public event Jump OnJumpRelease;

    public event ToggleWeapon OnWeaponChange;




    public InputComponent(Player player, InputActions actions, MovementComponent movementComp , AdvancedCombatController _newCombat)
    {
        Debug.Log(actions.horizontal);
        horizontal = actions.horizontal;
        jump = actions.jump;
        attackInput = actions.attackInput;
        changeWeapon = actions.changeWeapon;

        OnAttack += player.Attack;
        OnJump += movementComp.Jump;
        OnJumpRelease += movementComp.CancelJump;
        OnMovement += movementComp.Move;
        OnWeaponChange += _newCombat.ChangeWeapon;
    }


    public void Update()
    {

      
        OnMovement.Invoke(horizontal.action.ReadValue<Vector2>().x);
        
        if (jump.action.WasPressedThisFrame())
        {
            OnJump.Invoke();
        }
        if (jump.action.WasReleasedThisFrame())
        {
            OnJumpRelease?.Invoke();
        }
        if (attackInput.action.WasPerformedThisFrame())
        {
            OnAttack?.Invoke(attackInput.action.ReadValue<Vector2>());
        }
        if (changeWeapon.action.WasPerformedThisFrame())
        {
            OnWeaponChange?.Invoke();
        }
    }
}
