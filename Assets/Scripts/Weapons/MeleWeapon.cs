using UnityEngine;

public class MeleWeapon : Weapon
{
    public override void CastAttack(Vector2 AttackDir = default)
    {
        base.CastAttack(AttackDir);
        SpawnCollision(out _collisionPrefab);
    }
}
