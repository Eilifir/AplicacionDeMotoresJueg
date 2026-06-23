using UnityEngine;


public class Body : SizableCollisionWeapon
{

    private bool _IsActive;
    private CombatCollision _bodyCollision;
    public void ChangeActive(bool newState)
    {
        _IsActive = newState;
        
        if (newState) SpawnCollision(out _bodyCollision);
    }


    public override void SpawnCollision(out CombatCollision coll , Vector2 Dir = default , float Time = -0.5f, Vector2 Size = default)
    {
        base.SpawnCollision(out coll , Dir , Time , CollisionSize);
    }


    public void DestroyCollision()
    {
        if (_bodyCollision) Destroy(_bodyCollision.gameObject);
    }

}
