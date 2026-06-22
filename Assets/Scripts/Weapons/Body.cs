using UnityEngine;


public class Body : Weapon
{

    private bool _IsActive;
    private CombatCollision _bodyCollision;
    public void ChangeActive(bool newState)
    {
        _IsActive = newState;
        
        if (newState) SpawnCollision(out _bodyCollision);
    }


    public override void SpawnCollision(out CombatCollision coll , Vector2 Dir = default)
    {
        base.SpawnCollision(out coll , Dir);
    }


    public void DestroyCollision()
    {
        if (_bodyCollision) Destroy(_bodyCollision.gameObject);
    }

}
