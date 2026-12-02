using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] GameObject attack;
    [SerializeField] Transform catalyst;

    [SerializeField] GameObject ally;
    [SerializeField] Transform defensePoint;

    [SerializeField] float attackCooldown = 1f;
    [SerializeField] float deflectCooldown = 0.5f;
    float attackTimer;
    float deflectTimer;

    bool deflected = false;

    void Update()
    {
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }


        if (deflectTimer > 0)
        {
            deflectTimer -= Time.deltaTime;
        }
        else
        {
            deflected = false;
        }
    }

    public void Attack()
    {
        if (attackTimer <= 0)
        {
            animator.SetBool("isAttacking", true);
            attackTimer = attackCooldown;
        }
    }

    public void FinishAttacking()
    {
        animator.SetBool("isAttacking", false);
        Instantiate(attack, catalyst.position, transform.rotation);
    }

    public void Deflect()
    {
        if (deflectTimer <= 0)
        {
            Instantiate(ally, defensePoint.position, transform.rotation);
            deflectTimer = deflectCooldown;
            deflected = true;
        }
    }

    public Vector2 DefensePosition()
    {
        return defensePoint.position;
    }

    public bool Deflected()
    {
        return deflected;
    }
}
