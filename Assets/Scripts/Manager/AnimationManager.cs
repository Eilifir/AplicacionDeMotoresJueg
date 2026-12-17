using UnityEditor.SceneManagement;
using UnityEngine;

/*
 Codigo que actualiza la animacion del player
TPFINAL Ezequiel Totaro
 
 */
[System.Serializable]
public class AnimationManager : IUpdatable
{
    private Rigidbody2D _rigidbody;
    private Animator _animatorComponent;
    public AnimationManager(AdvancedCombatController combat , Rigidbody2D rB , Animator Anim)
    {
        combat.OnWeaponChanged += ChangedWeapon;
        _rigidbody = rB;
        _animatorComponent = Anim;
        
    }


    public void ChangedWeapon(Sprite WeaponSprite , int WeaponIndex)
    {
        _animatorComponent.SetTrigger("WeaponChanged");
        _animatorComponent.SetInteger("WeaponId", WeaponIndex);
        
    }

    public void Update()
    {
        Vector2 Movement = _rigidbody.linearVelocity;
        _animatorComponent.SetInteger("VertVel", (int)Movement.y);
        _animatorComponent.SetBool("Moving", (Movement.x != 1));
    }
}
