
using UnityEngine;
using UnityEngine.InputSystem;
/*------------------------------------------------------*/
/* Este codigo tiene el deber recibir y comunicar datos */
/* Estos siendo:                                        */
/*  -Movimiento                                         */
/*  -Inputs                                             */
/*  -si esta atacando                                   */
/*  -si esta en el suelo                                */
/* TPFinal - Federico Viel                              */
/*------------------------------------------------------*/
public class Player : Entity
{
    #region Variables and references
    //--------------------Variables--------------------//
    [SerializeField] private float jumpStrength;
    [SerializeField] private bool hasDoubleJump;
    //------------------Input Actions------------------//
    [SerializeField] private InputActionReference horizontal;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference attackInput;
    [SerializeField] private InputActionReference changeWeapon;
    //--------------------References-------------------//
    [SerializeField] UIController UiComp;
    [SerializeField] private InputComponent inputComp;
    [SerializeField] private AdvancedCombatController AdCombatComp;
    private Rigidbody2D rb;
    private InputActions actions;
    private AnimationManager _animator;
    protected AdvancedCombatController CombatComponent;
    #endregion

    private void Awake()
    {
        GameHandler.Instance.player = this;
    }
    private void Start()
    {
        actions.horizontal = horizontal;
        actions.jump = jump;
        actions.attackInput = attackInput;
        actions.changeWeapon = changeWeapon;
        rb = GetComponent<Rigidbody2D>();
        moveComp = new MovementComponent(rb,this);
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
        AdCombatComp.ChangeDir(attackdirection);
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
