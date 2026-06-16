using UnityEngine;

public class Player : Entity
{

    protected AdvancedCombatController CombatComponent;
    private void Start()
    {
        healthComp = GetComponent<HealtComponent>();
        combatComp = GetComponent<AdvancedCombatController>();
    }
    public bool IsAttacking()
    {
        return false;
    }
    public bool IsGrounded()
    {
        return false;
    }
}
