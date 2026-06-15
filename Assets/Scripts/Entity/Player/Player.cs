using UnityEngine;

public class Player : Entity
{
    private void Start()
    {
        healthComp = GetComponent<HealtComponent>();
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
