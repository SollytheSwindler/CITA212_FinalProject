using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [Header("Shooting SFX")]
    [SerializeField] AudioClip playerAttack;

    [Header("Damage SFX")]
    [SerializeField] AudioClip bossAttack;

    static AudioManager instance;

    AudioSource music;

    void Awake()
    {
        ManageSingleton();
    }

    void Start()
    {
        music = GetComponent<AudioSource>();
    }

    void Update()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (!music.isPlaying && currentScene == "Boss Arena")
        {
            music.Play();
        }
        else if (currentScene != "Boss Arena")
        {
            music.Stop();
        }
    }

    void ManageSingleton()
    {
        if (instance != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void PlayPlayerAttackSFX()
    {
        PlayAudioClip(playerAttack);
    }

    public void PlayBossAttackSFX()
    {
        PlayAudioClip(bossAttack);
    }

    void PlayAudioClip(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }
    }
}
