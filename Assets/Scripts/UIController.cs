using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class UIController : IDisposable
{
    [SerializeField] private Image LifeBar;
    [SerializeField] private Image WeaponSprite;
    private float MaxLife;
    public void Initialize(HealtComponent HealComp , AdvancedCombatController Combat)
    {
        Combat.OnWeaponChanged += ChangeWeaponSprite;
        EventManager<GameEvent>.Subscribe<PlayerHealtChanged>(GameEvent.PlayerHealthChanged, UpdateLife);
    }

    public void UpdateLife(PlayerHealtChanged data)
    {
        LifeBar.fillAmount = data.Current / data.Max;
    }

    public void ChangeWeaponSprite(Sprite newSprite =  null , int Index = 0)
    {
        WeaponSprite.sprite = newSprite;
    }

    public void Dispose()
    {
        EventManager<GameEvent>.Unsubscribe<PlayerHealtChanged>(GameEvent.PlayerHealthChanged, UpdateLife);
    }

}
