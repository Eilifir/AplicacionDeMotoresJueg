using UnityEngine;

public abstract class Proyectile : MonoBehaviour
{
    private Vector2 Dir;

    [SerializeField] float _speed = 1.0f;

    [SerializeField]
    private CombatCollision hitbox;
    
    public Weapon _ParentWeapon ;

    public void Init(Weapon ParentWeapon , bool FromPlayer , float speed = 10)
    {
        hitbox.Inittialize(ParentWeapon, FromPlayer);
        _speed = speed;


    } 
    public void SetDir(Vector2 newDir )
    {
        Dir = newDir;

        if (newDir == new Vector2(-1 , 0.0f)) { transform.Rotate(0, 0, 180); }
        

    }



    public void FixedUpdate()
    {
        transform.position += transform.right * _speed * Time.deltaTime;
    }

}
