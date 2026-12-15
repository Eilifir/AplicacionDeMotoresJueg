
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


    //--------------------Variables--------------------//
    [SerializeField] private float jumpStrength;
    [SerializeField] private bool hasDoubleJump;
    //------------------Input Actions------------------//
    [SerializeField] private InputActionReference horizontal;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference attackInput;
    [SerializeField] private InputActionReference changeWeapon;
    //--------------------References-------------------//

    [SerializeField]private InputComponent inputComp;
    private Rigidbody2D rb;
    private InputActions actions;
    [SerializeField]
    private AdvancedCombatController AdCombatComp;
    private AnimationManager _animator;

    [SerializeField] UIController UiComp;
    protected AdvancedCombatController CombatComponent;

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
        
        AdCombatComp.StartComponent();

        inputComp = new InputComponent(this, actions, moveComp, AdCombatComp);

        healthComp.OnEntityDamaged += OnRecievedDamage;
        healthComp.OnentityHealed += OnHeal;

        UiComp.Initialize(healthComp , AdCombatComp);


        _animator = new AnimationManager(AdCombatComp , GetComponent<Rigidbody2D>() , GetComponent<Animator>());

    }
    private void Update()
    {
        
        inputComp.Update();
        _animator.Update();
        moveComp.Update();

    }
    public override void Attack(Vector2 attackdirection)
    {
        if (IsAttacking()) { return; }
        combatComp.ChangeDir(attackdirection);
        AdCombatComp.TryAttack();
    }

    public override void Die()
    {
        EventManager<GameEvent>.Publish(GameEvent.PlayerDied, new PlayerDied());
    }

    protected override void OnRecievedDamage(float RemainingLife)
    {
        base.OnRecievedDamage(RemainingLife);
        var healthStruct = new PlayerHealtChanged(RemainingLife, healthComp.MaxLife);
        EventManager<GameEvent>.Publish<PlayerHealtChanged>(GameEvent.PlayerHealthChanged, healthStruct);
    }
    private void OnHeal(float newLife)
    {
        var healthStruct = new PlayerHealtChanged(newLife, healthComp.MaxLife);
        EventManager<GameEvent>.Publish<PlayerHealtChanged>(GameEvent.PlayerHealthChanged, healthStruct);
    }
    private void OnDestroy()
    {
        UiComp.Dispose();
    }


}
