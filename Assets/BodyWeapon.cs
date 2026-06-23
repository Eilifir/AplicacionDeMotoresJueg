using UnityEngine;

public class BodyWeapon : SizableCollisionWeapon
{
    public void StartWEapon(Entity parent , Vector2 Direction)
    {
        SpawnCollision(out _collisionPrefab, Direction , -0.5f , CollisionSize);

    }
}
