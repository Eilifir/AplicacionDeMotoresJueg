using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class UIController
{
    [SerializeField] private Image LifeBar;
    [SerializeField] private Image WeaponSprite;
    private float MaxLife;
    public void Initialize(HealtComponent HealComp , AdvancedCombatController Combat)
    {
        HealComp.OnEntityDamaged += UpdateLife;
        HealComp.OnentityHealed += UpdateLife;
        MaxLife = HealComp.MaxLife;

        Combat.OnWeaponChanged += ChangeWeaponSprite;
        
    }

    public void UpdateLife(float current)
    {
        LifeBar.fillAmount = current / MaxLife ;
    }

    public void ChangeWeaponSprite(Sprite newSprite =  null , int Index = 0)
    {
        WeaponSprite.sprite = newSprite;
    }

}
