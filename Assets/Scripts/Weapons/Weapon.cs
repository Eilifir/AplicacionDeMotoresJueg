using System.Collections;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    protected Vector2 DefaultDir = new Vector2(1, 0);
    protected bool _isEquiped = false;
    protected float _attackCd = 1.0f;
    protected bool _attackReady = true;
    protected Entity _entityControlling;

    [SerializeField]
    protected float _distanceOffset;

    public float Damage =10;

    [SerializeField]
    protected CombatCollision _collisionPrefab;

    public void ChangeEntity(Entity entity)
    {
        _entityControlling = entity;
    }

    public virtual void CastAttack(Vector2 AttackDir = default)
    {
        if (_attackReady)
        {
            _attackReady = false;
            StartCoroutine(AttackCD());
        }
    }

    protected IEnumerator AttackCD()
    {

        yield return new WaitForSeconds(_attackCd);
        _attackReady = true;
    }


    public virtual void SpawnCollision(out CombatCollision coll)
    {
        bool who = (_entityControlling is Player) ? true : false;
        CombatCollision inscoll = Instantiate(_collisionPrefab );
        coll = inscoll.GetComponent<CombatCollision>();
        Vector2 position = (Vector2)_entityControlling.transform.position + (DefaultDir * _distanceOffset);
        inscoll.transform.position = position;
        inscoll.Inittialize(this, who, 0.10f);
        
    }

    public void Equip(Entity newParent)
    {
        _isEquiped = true;
        _entityControlling = newParent;
    }

    public void DequipWeapon()
    {
        _isEquiped = false;
    }





}