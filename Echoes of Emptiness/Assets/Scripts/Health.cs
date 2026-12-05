using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField] int health = 100;
    [SerializeField] bool isPlayer;
    [SerializeField] PlayerCombat playerCombat;
    [SerializeField] float hitStun = 0.5f;
    [SerializeField] ParticleSystem deathEffect;

    SpriteRenderer spriteRenderer;
    float timer;
    public Deathscreen deathscreen;

    AudioSource music;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = Color.white;
        music = FindAnyObjectByType<AudioSource>();
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }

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
        timer = hitStun;
        spriteRenderer.color = Color.red;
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
            SceneManager.LoadScene("Death Message");
        }
        else
        {
            Destroy(gameObject);
        }
        PlayHitParticles();
        Destroy(gameObject);
        music.Stop();
        if (isPlayer)
        {
            Time.timeScale = 2f;
            SceneManager.LoadScene("Death Message");
        }
        else
        {
            Time.timeScale = 2f;
            SceneManager.LoadScene("End Game");
        }
    }

    void PlayHitParticles()
    {
        if (deathEffect != null)
        {
            ParticleSystem particles = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(particles, particles.main.duration);
        }
    }

    public int GetHealth()
    {
        return health;
    }
}
