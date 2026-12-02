using UnityEngine;

public class AllyDeflect : MonoBehaviour
{
    Animator animator;
    GameObject player;
    PlayerCombat playerCombat;

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player");
        playerCombat = FindAnyObjectByType<PlayerCombat>();
    }

    void Update()
    {
        if (playerCombat.Deflected())
        {
            transform.localScale = new Vector2(Mathf.Sign(player.transform.localScale.x), 1f);
            transform.position = playerCombat.DefensePosition();
            animator.SetBool("isDefending", true);
        }
    }

    void Dissipate()
    {
        Destroy(gameObject);
    }
}
