using UnityEngine;

/*
 Colision d combate que no se autodestruye nunca (Usada para que los enemigos golpeen al tocar al 
jugador)
 TPFINAL Ezequiel Totaro
 */
public class PermanentCombatCollision : CombatCollision
{

    public override void Inittialize(Weapon _weapon, bool fromWho, float TimeAlive = 10.0f, Vector2 Size = default, Proyectile ArrowToDestroy = null)
    {
        _parentWeapon = _weapon;

        _fromPlayer = fromWho;


        // Esto del time -0.5 es un valor arbitrario mio para tenr colisiones que no se destruyan

        if (TimeAlive != -5.0f) Destroy(this.gameObject, TimeAlive);
        arrow = ArrowToDestroy;

        if (Size != default)
        {
            GetComponent<BoxCollider>().size = Size;
        }
    }

}
