using UnityEngine;

public class BodyWeapon : SizableCollisionWeapon
{

    [SerializeField]
    protected bool SelfActivate = false;

 
    private void Start()
    {
        
        if (SelfActivate) StartWEapon(_entityControlling, DefaultDir);
    }


    public void StartWEapon(Entity parent , Vector2 Direction)
    {
        SpawnCollision(out _collisionInstance, Direction , -5.0f , CollisionSize);


        _collisionInstance.transform.parent = this.transform;

    }
}
