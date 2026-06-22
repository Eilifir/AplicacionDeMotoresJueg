using System.Collections;
using UnityEngine;


public class HealtComponent : MonoBehaviour
{
    [SerializeField]
    private float CurrentLife;
    [SerializeField]
    public float MaxLife;
    private Entity ParentEntity;

    [SerializeField] private float CdTime = 0.5f;

    private bool DamageCd = false;

    public delegate void entityDamaged(float RemainingLife);

    public entityDamaged OnEntityDamaged = delegate { };

    private void Start()
    {
        ParentEntity = GetComponent<Entity>();
        CurrentLife = MaxLife;
    }

    public void TakeDamage(float DamageTaken)
    {
        if (DamageCd) return;
        StartCoroutine(DamageCD());
        CurrentLife -= DamageTaken;
        OnEntityDamaged?.Invoke(CurrentLife);
   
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


    private IEnumerator DamageCD()
    {
        DamageCd = true;
        yield return new WaitForSeconds(CdTime);
        DamageCd = false;
    }

}
