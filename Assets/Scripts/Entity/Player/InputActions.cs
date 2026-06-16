using UnityEngine;
using UnityEngine.InputSystem;
/*-------------------------------------------------------*/
/* Esto es simplemente un struct para no tener que armar */
/* la madre de todos los constructores en InputComponent */
/*                                                       */
/* i'm making the mother of all omelettes jack           */
/*       -Senator Amstrong not knowing what a struct was */
/*                                                       */
/* si esto de alguna casualidad se rompe nunca mas toco  */
/* una pc -Fede                                          */
/*-------------------------------------------------------*/
public struct InputActions
{
    public InputActionReference horizontal;
    public InputActionReference jump;
    public InputActionReference attackInput;
    public InputActionReference changeWeapon;
}
