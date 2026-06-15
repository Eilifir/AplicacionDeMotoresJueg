using UnityEngine;

public abstract class Proyectile : MonoBehaviour
{
    private Vector2 Dir;

    [SerializeField] float _speed = 1.0f;

    [SerializeField]
    private CombatCollision hitbox;
    public void Init(Weapon ParentWeapon , bool FromPlayer)
    {
        hitbox.Inittialize(ParentWeapon, FromPlayer);
    } 
    public void SetDir(Vector2 newDir)
    {
        Dir = newDir;
    }


    public void FixedUpdate()
    {
        transform.position += transform.right * _speed * Time.deltaTime;
    }

}
