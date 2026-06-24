using UnityEngine;

public class MeleWeapon : SizableCollisionWeapon
{
    CombatCollision CollisionInstance;

    [SerializeField]
    Animator SlashFedback;

    Animator SlashInstance;

    public override void CastAttack(Vector2 AttackDir = default)
    {
        if (!_attackReady) return;
        base.CastAttack(AttackDir);
        SpawnCollision(out CollisionInstance , AttackDir , 0.1f , CollisionSize );

        if (!SlashInstance)
        {
            SlashInstance = Instantiate(SlashFedback);
        }
        
         


            
            SlashInstance.transform.position = CollisionInstance.transform.position;
            float angulo = Mathf.Atan2(AttackDir.y, AttackDir.x) * Mathf.Rad2Deg;
            SlashInstance.transform.rotation = Quaternion.Euler(0, 0, angulo);
            SlashInstance.SetTrigger("Attacked");


        

        
    }
}
