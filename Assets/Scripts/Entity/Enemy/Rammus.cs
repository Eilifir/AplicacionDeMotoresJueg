using System.Collections;
using UnityEngine;

//TPFinal - Nahuel Méndez 
public class Rammus : TrapDamage
{
    [Header ("Atributos Rammus")]
    [SerializeField] private float velocidad;
    [SerializeField] private float rango;
    [SerializeField] private float checkeoRetraso;
    [SerializeField] private LayerMask playerleyer;
    private float checkeoTiempo;
    private Vector3 destination;
    private Vector3[] directions = new Vector3[4];


    private void OnEnable()
    {
        CalcuateDirections();
        Stop();
    }
    private bool ataque;
    private void Update()
    {
        // Si rammus ataca lo llevamos hasta el final, de no ser asi, no hacemos nada.
        if (ataque)
            transform.Translate(destination * Time.deltaTime);
        else checkeoTiempo += Time.deltaTime;
        if (checkeoTiempo > checkeoRetraso)
            CheckForPlayer();
    }

    private void CheckForPlayer()
    {
        // chckeame que rammus esta viendo al player en 4 direcciones.
        for (int i = 0; i < directions.Length; i++)
        {
            Debug.DrawRay(transform.position, directions[i], Color.red);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, directions[i], rango, playerleyer);

            if (hit.collider != null && !ataque)
            {
                StopAllCoroutines();
                print("Se toco el player");
                ataque = true;
                StartCoroutine(EmergencyStop());
                destination = directions[i];
                checkeoTiempo = 0;
            }
        }
    }
    private void CalcuateDirections()
    {
        directions[0] = transform.right * rango; //Direccion derecha.
        directions[1] = -transform.right * rango; //Direccion izquierda.
        directions[2] = transform.up * rango; //Direccion arriba.
        directions[3] = -transform.up * rango; //Direccion abajo.
    }
        private void Stop()
    {
        destination = transform.position; // cuando ataca siempre se mueve hacia el destino, pero si es la posición actual, PARA.
        ataque = false;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);    
        Stop();// Se detiene cuando pega en algo.
    }


    private IEnumerator EmergencyStop()
    {
        yield return new WaitForSeconds(1.5f);
        ataque = false ;
        Stop();
    }
}
