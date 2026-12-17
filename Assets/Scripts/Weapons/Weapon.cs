using System.Collections;
using UnityEngine;

/*
 La clase base de las armas 

    TPFINAL Ezequiel Totaro
 
 */
public abstract class Weapon : MonoBehaviour
{

    public enum WeaponType
    {
        MELE,
        RANGED,
        BODY
    }

    public WeaponType type;

    protected Vector2 DefaultDir = new Vector2(1, 0);
    protected bool _isEquiped = false;
    [SerializeField]
    protected float _attackCd = 1.0f;
    protected bool _attackReady = true;
    [SerializeField]
    protected Entity _entityControlling;

    [SerializeField]
    protected float _distanceOffset;

    public float Damage =10;

    [SerializeField]
    protected CombatCollision _collisionPrefab;
    protected CombatCollision _collisionInstance;

    public Sprite WeaponSprite;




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
        else { return; }
    }

    protected IEnumerator AttackCD()
    {

        yield return new WaitForSeconds(_attackCd);
        _attackReady = true;
    }


    public virtual void SpawnCollision(out CombatCollision coll , Vector2 Dir , float CollDuration = 0.1f , Vector2 size = default)
    { 
        bool who = (_entityControlling is Player) ? true : false;

        coll = Instantiate(_collisionPrefab);
       
        Vector2 position = (Vector2)_entityControlling.transform.position + (Dir * _distanceOffset);
        coll.transform.position = position;
        coll.Inittialize(this, who, CollDuration , size);
        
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