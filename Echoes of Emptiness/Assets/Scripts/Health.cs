using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField] int health = 100;
    public bool isPlayer;
    public Deathscreen deathscreen;

    void Start()
    {
        
    }
    [SerializeField] bool isPlayer;
    [SerializeField] PlayerCombat playerCombat;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isPlayer && playerCombat.Deflected()) return;

        DamageDealer damageDealer = other.GetComponent<DamageDealer>();

        if (damageDealer != null)
        {
            TakeDamage(damageDealer.GetDamage());
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isPlayer)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("DeathScene");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int GetHealth()
    {
        return health;
    }
}
