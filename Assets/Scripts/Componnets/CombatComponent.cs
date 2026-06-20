using Unity.VisualScripting;
using UnityEngine;


public abstract class CombatComponent : MonoBehaviour {

    protected Weapon CurrentWeapon;
    protected Vector2 LastDir = new Vector2(1.0f, 0.0f);
    public void TryAttack()
    {
      
        CurrentWeapon.CastAttack(LastDir);
    }


    public void ChangeDir(float newDir)
    {
        print(newDir);
        if (newDir != 0) LastDir.x = newDir;
    }
}
