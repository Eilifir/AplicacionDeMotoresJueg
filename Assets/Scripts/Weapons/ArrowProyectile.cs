using UnityEngine;

public class ArrowProyectile : Proyectile
{
    
    
    
    // Esto es para debug nomas
    public bool Debug = true;
    public Weapon arco;


    private void Start()
    {
        
        if (Debug) Init(arco, true);
    }
}
