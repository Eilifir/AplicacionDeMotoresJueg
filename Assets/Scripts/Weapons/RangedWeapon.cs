
using UnityEngine;

public class RangedWeapon : Weapon
{
    [SerializeField]
    private Proyectile _arrow;


    public override void CastAttack(Vector2 AttackDir = default)
    {
       
        
        if (true /*_attackReady*/)
        {
            
            _attackReady = false;
            StartCoroutine(AttackCD());
            SpawnCollision(out _collisionPrefab);
        }
    }

    public override void SpawnCollision(out CombatCollision coll)
    {
        bool who = (_entityControlling is Player) ? true : false;
         
        Proyectile _insProyectile = Instantiate (_arrow);
        Vector2 position = (Vector2)_entityControlling.transform.position + (DefaultDir * _distanceOffset);
        _insProyectile.transform.position = position;

        //CAMBIAR DEFAULTDIR CON LA QUE SE SOBREESCRIBA
        _insProyectile.SetDir(DefaultDir);
        coll = _insProyectile.GetComponent<CombatCollision>();
    }
}
