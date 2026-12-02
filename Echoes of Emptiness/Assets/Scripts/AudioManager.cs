using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Shooting SFX")]
    [SerializeField] AudioClip playerAttack;

    [Header("Damage SFX")]
    [SerializeField] AudioClip bossAttack;

    static AudioManager instance;

    void Awake()
    {
        ManageSingleton();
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
