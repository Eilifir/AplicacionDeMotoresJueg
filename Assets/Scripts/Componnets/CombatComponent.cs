

using UnityEngine;

[System.Serializable]
public abstract class CombatComponent 
{
    [SerializeField]
    protected Weapon CurrentWeapon;
    [SerializeField]
    protected Vector2 LastDir = new Vector2(1.0f, 0.0f);
    public void TryAttack()
    {
      
        CurrentWeapon.CastAttack(LastDir);
    }


    public void ChangeDir(Vector2 newDir)
    {
  
        if (newDir != Vector2.zero) LastDir = newDir;
    }
}
