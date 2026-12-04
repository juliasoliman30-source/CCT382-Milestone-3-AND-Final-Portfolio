using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public GameEventSO healthChangedEvent;
    public HealthSO health;
    public Slider slider;
    public AudioSource audioSource;

    private void OnEnable()
    {
        healthChangedEvent.OnRaised += OnHealthChanged;
    }

    private void OnDisable()
    {
        healthChangedEvent.OnRaised -= OnHealthChanged;
    }

    private void Start()
    {
        slider.maxValue = health.startingHealth;
        slider.value = health.currentHealth;
    }

    private void OnHealthChanged()
    {
        slider.value = health.currentHealth;
        audioSource.Play();
    }
}
