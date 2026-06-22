using UnityEngine;

public class MeleWeapon : Weapon
{
    CombatCollision CollisionInstance;
    public override void CastAttack(Vector2 AttackDir = default)
    {
        base.CastAttack(AttackDir);
        SpawnCollision(out CollisionInstance , AttackDir);
    }
}
