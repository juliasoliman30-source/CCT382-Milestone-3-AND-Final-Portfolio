using UnityEngine;

public class HealthSO : ScriptableObject
{
    public float startingHealth = 100f;
    public float currentHealth = 100f;
    public GameEventSO healthChangedEvent;
    private void OnEnable()
    {
        currentHealth = startingHealth;
    }

    public void ResetHealth()
    {
        currentHealth = startingHealth;
    }

    public void Subtract(float amount)
    {
        float before = currentHealth;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        Debug.Log("[HealthSO] health " + before + " -> " + currentHealth);

        if (healthChangedEvent != null) healthChangedEvent.Raise();
    }
}
