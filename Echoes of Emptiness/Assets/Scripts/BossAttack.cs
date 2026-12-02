using UnityEngine;

public class BossAttack : MonoBehaviour
{
    GameObject playerInstance;
    Rigidbody2D rigidbody;
    BossController boss;
    Animator animator;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        boss = FindAnyObjectByType<BossController>();
        animator = GetComponent<Animator>();
        playerInstance = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        if (playerInstance  != null)
        {
            transform.position = playerInstance.transform.position;
        }
        else
        {
            transform.position = transform.position;
        }
    }

    void Dissipate()
    {
        Destroy(gameObject);
    }
}
