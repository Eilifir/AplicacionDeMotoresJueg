using System.Collections;
using System.Xml;
using UnityEngine;


public class HealtComponent : MonoBehaviour, IDamageable, IHealable
{
    [SerializeField]
    private float CurrentLife;
    [SerializeField]
    public float MaxLife;
    private Entity ParentEntity;

    [SerializeField] private float CdTime = 0.5f;

    private bool DamageCd = false;

    public delegate void entityDamaged(float RemainingLife);
    public delegate void EntittyHealed(float newLife);

    public entityDamaged OnEntityDamaged = delegate { };
    public EntittyHealed OnentityHealed  = delegate { };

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
        OnentityHealed?.Invoke(CurrentLife);
    }

    public Entity GetEntity() 
    { 
        return ParentEntity;
    }


    private IEnumerator DamageCD()
    {
        if (TryGetComponent<SpriteRenderer>(out SpriteRenderer render))
        {
            render.color = Color.red;
        }
        DamageCd = true;
        yield return new WaitForSeconds(CdTime);
        DamageCd = false;

        // No me acordaba que podia usar la variable devuelta de un out de afuera
        // Igual si no se define render por que no existe el componente no se va 
        // a intentar llamar aca abajo
        if (GetComponent<SpriteRenderer>() != null)
        {
            render.color = Color.white;
        }

    }

}
