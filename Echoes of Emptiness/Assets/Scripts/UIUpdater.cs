using UnityEngine;
using UnityEngine.UI;

public class UIUpdater : MonoBehaviour
{
    [Header("Player Health")]
    [SerializeField] Slider playerHealthSlider;
    [SerializeField] Health playerHealth;

    [Header("Boss Health")]
    [SerializeField] Slider bossHealthSlider;
    [SerializeField] Health bossHealth;

    void Start()
    {
        playerHealthSlider.maxValue = playerHealth.GetHealth();
        bossHealthSlider.maxValue = bossHealth.GetHealth();
    }

    void Update()
    {
        playerHealthSlider.value = playerHealth.GetHealth();
        bossHealthSlider.value = bossHealth.GetHealth();
    }
}
