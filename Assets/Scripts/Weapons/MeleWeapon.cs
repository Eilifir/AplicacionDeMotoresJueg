using UnityEngine;

public class MeleWeapon : SizableCollisionWeapon
{
    CombatCollision CollisionInstance;
    public override void CastAttack(Vector2 AttackDir = default)
    {
        base.CastAttack(AttackDir);
        SpawnCollision(out CollisionInstance , AttackDir , 0.1f , CollisionSize );
    }
}
