using UnityEngine;
using UnityEngine.InputSystem;
/*------------------------------------------------------*/
/* Este codigo tiene el deber recibir y comunicar datos */
/* Estos siendo:                                        */
/*  -Movimiento                                         */
/*  -Inputs                                             */
/*  -si esta atacando                                   */
/*  -si esta en el suelo                                */
/* Persona a cagar a pedos si algo sale mal: Fede       */
/*------------------------------------------------------*/
public class Player : Entity
{
    #region Variables y referencias
    //---------------------Weapons---------------------//
    private enum Weapons { Sword, Bow}
    private Weapons weapon;
    //--------------------Variables--------------------//
    [SerializeField] private float jumpStrength;
    [SerializeField] private bool hasDoubleJump;
    //------------------Input Actions------------------//
    [SerializeField] private InputActionReference horizontal;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference attackInput;
    [SerializeField] private InputActionReference changeWeapon;
    //--------------------References-------------------//
    [SerializeField] private Transform groundCheck;
    private InputComponent inputComp;
    private Rigidbody2D rb;
    private InputActions actions;
    private AdvancedCombatController AdCombatComp;

    #endregion

    private void Start()
    {
        actions.horizontal = horizontal;
        actions.jump = jump;
        actions.attackInput = attackInput;
        actions.changeWeapon = changeWeapon;
        rb = GetComponent<Rigidbody2D>();
        moveComp = new MovementComponent(rb,this);
        GameHandler.Instance.player = this;
        
        
        healthComp = GetComponent<HealtComponent>();
        AdCombatComp = GetComponent<AdvancedCombatController>();

        inputComp = new InputComponent(this, actions, moveComp, AdCombatComp);


    }
    private void Update()
    {
        inputComp.GetInputs();
    }
    public override void Attack()
    {
        base.Attack();
        AdCombatComp.TryAttack();
    }

    public override void Die()
    {
            GameHandler.Instance.RestartLevel();
    }

    protected AdvancedCombatController CombatComponent;

    #region Checkeos de "estado"
    public bool IsAttacking()
    {
        if(!canAttack) { return true; }
        return false;
    }
    public bool IsGrounded()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(groundCheck.position, 0.2f);
        foreach (Collider2D hit in hits)
        {
            if(hit.gameObject.CompareTag("Ground")) return true;
        }
        return false;
    }
    #endregion
}
