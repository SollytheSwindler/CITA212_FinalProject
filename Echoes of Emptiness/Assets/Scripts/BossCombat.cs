using UnityEngine;

public class BossCombat : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] GameObject attack;

    [SerializeField] float cooldown = 5f;
    float timer;

    GameObject player;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        timer = cooldown;
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }

    public void Attack()
    {
        if (timer <= 0 && player != null)
        {
            animator.SetBool("isAttacking", true);
            timer = cooldown;
        }
    }

    public void FinishAttacking()
    {
        animator.SetBool("isAttacking", false);
        Instantiate(attack, player.transform.position, transform.rotation);
    }
}
