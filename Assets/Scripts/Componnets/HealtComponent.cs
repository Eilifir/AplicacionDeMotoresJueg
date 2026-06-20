using UnityEngine;

public class HealtComponent : MonoBehaviour
{
    [SerializeField]
    private float CurrentLife;
    [SerializeField]
    private float MaxLife;
    private Entity ParentEntity;


    private void Start()
    {
        ParentEntity = GetComponent<Entity>();
        CurrentLife = MaxLife;
    }

    public void TakeDamage(float DamageTaken)
    {
        CurrentLife -= DamageTaken;
        if (CurrentLife <= 0)
        {
            ParentEntity.Die();
            return;
        }
   
    }


    public void RestoreHealt(float HealtAmount)
    {
        CurrentLife += HealtAmount;
        if (CurrentLife >= MaxLife)
        {
            CurrentLife = MaxLife;
        }
    }

    public Entity GetEntity() 
    { 
        return ParentEntity;
    }

}
