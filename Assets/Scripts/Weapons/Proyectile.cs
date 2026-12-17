
using UnityEngine;
/*
 Clase base de proyectil

 TPFINAL Ezequiel - Totaro
 
 */
public abstract class Proyectile : MonoBehaviour
{
    private Vector2 Dir;

    [SerializeField] float _speed = 1.0f;

    [SerializeField]
    private CombatCollision hitbox;
    
    public Weapon _ParentWeapon ;

    public void Init(Weapon ParentWeapon , bool FromPlayer , float speed = 10 )
    {

        Vector2 size = default;
        hitbox.Inittialize(ParentWeapon, FromPlayer , 10.0f , size, this);
        _speed = speed;
        _ParentWeapon = ParentWeapon;


    } 
    public void SetDir(Vector2 newDir )
    {
        
        float angulo = Mathf.Atan2(newDir.y, newDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0,0,angulo);


    }



    public void FixedUpdate()
    {
        transform.position += transform.right * _speed * Time.deltaTime;
    }

    public void Obliterate()
    {
        Destroy(gameObject);
    }

}
