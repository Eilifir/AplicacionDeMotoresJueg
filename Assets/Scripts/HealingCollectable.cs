
using UnityEngine;

/*
 Clase de colecccionable que cura al jugador cuando lo agarra
TPFINAl Ezequiel Totaro
 */
public class HealingCollectable : Collectable
{
    [SerializeField] private float HealtRestored;

    public override void Collected(Player player)
    {
        player.gameObject.GetComponent<HealtComponent>().RestoreHealt(HealtRestored);
        Destroy(this.gameObject);
    }


}
