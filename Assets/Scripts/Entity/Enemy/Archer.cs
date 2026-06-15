using UnityEngine;
using System.Collections;

public class Archer : Enemy
{
    [SerializeField] float dashDistance;
    [SerializeField] GameObject arrow;
    private float dashCd = 5f;
    private bool canDash;

    
    protected override void Update()
    {
        base.Update();
        if(Vector2.Distance(transform.position, player.transform.position) < 2f && canDash)
        {
            BackwardDash();
            StartCoroutine(DashCd());
        }
    }

    public void BackwardDash()
    {
        if(transform.localScale.x <0f)
        {
            this.GetComponent<Rigidbody2D>().AddForce(Vector2.left * 20f, ForceMode2D.Impulse);
        }
        else
        {
            this.GetComponent<Rigidbody2D>().AddForce(Vector2.left * -20f, ForceMode2D.Impulse);
        }
    }

    public override void Attack()
    {
        base.Attack();
        if(canAttack)
        {
            GameObject arrowSpawned = Instantiate(arrow, transform.position, Quaternion.identity);
            arrowSpawned.GetComponent<Arrow>().SetTarget(player.transform);
        }
    }
    
    private IEnumerator DashCd()
    {
        canDash = false;
        yield return new WaitForSeconds(dashCd);
        canDash = true;
    }
}
