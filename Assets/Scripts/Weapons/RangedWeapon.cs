
using UnityEngine;

public class RangedWeapon : Weapon
{
    [SerializeField]
    private Proyectile _arrow;

    private float Direction;
    public override void CastAttack(Vector2 AttackDir = default)
    {
       
        
        if (true /*_attackReady*/)
        {
            
            _attackReady = false;
            StartCoroutine(AttackCD());
            SpawnCollision(out _collisionPrefab);
            Direction = AttackDir.x;
        }
    }

    public override void SpawnCollision(out CombatCollision coll)
    {
        bool who = (_entityControlling is Player) ? true : false;
         
        Proyectile _insProyectile = Instantiate (_arrow);
        _insProyectile.SetDir(new Vector2(Direction, 0));
     

        Vector2 position = (Vector2)_entityControlling.transform.position + (new Vector2(Direction ,0) * _distanceOffset);
        _insProyectile.transform.position = position;

        //CAMBIAR DEFAULTDIR CON LA QUE SE SOBREESCRIBA
        
        coll = _insProyectile.GetComponentInChildren<CombatCollision>();
        coll._parentWeapon = this;
    }
}
