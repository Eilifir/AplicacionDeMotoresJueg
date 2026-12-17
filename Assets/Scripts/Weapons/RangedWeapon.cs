
using UnityEngine;
/*
 Clase RangedWeapon que es el arco

TPFINAL Ezequiel Totaro
 */
public class RangedWeapon : Weapon
{
    [SerializeField]
    private Proyectile _arrow;

    private float Direction;
    public override void CastAttack(Vector2 AttackDir = default)
    {
       
        
        if (_attackReady)
        {
            
            _attackReady = false;
            StartCoroutine(AttackCD());
            SpawnCollision(out _collisionPrefab , AttackDir);
            Direction = AttackDir.x;
        }
    }

    public override void SpawnCollision(out CombatCollision coll , Vector2 Dir = default , float Time = 10.0f , Vector2 Size = default)
    {
        bool who = (_entityControlling is Player) ? true : false;
         
        Proyectile _insProyectile = Instantiate (_arrow);
       
        _insProyectile.SetDir(Dir);
        _insProyectile.Init(this, who, 10);

        Vector2 position = (Vector2)_entityControlling.transform.position + (new Vector2(Direction ,0) * _distanceOffset);
        position.y += 0.1f;     //para evitar que colisione de una con el suelo y se rompa
        _insProyectile.transform.position = position;

        
        coll = _insProyectile.GetComponentInChildren<CombatCollision>();
        _insProyectile.GetComponentInChildren<CombatCollision>()._parentWeapon = this;
    }
}
