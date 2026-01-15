using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class HealthChangedEvent : UnityEvent<int, int> { }

public class HealthSystem : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public HealthChangedEvent onHealthChanged = new HealthChangedEvent();
    public UnityEvent onDeath;

    void Awake()
    {
        currentHealth = maxHealth;
        onHealthChanged.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        onHealthChanged.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        onHealthChanged.Invoke(currentHealth, maxHealth);
    }

    public void UpdateMaxHealth(int newMaxHealth)
    {
        maxHealth = newMaxHealth;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        onHealthChanged.Invoke(currentHealth, maxHealth);
    }

    void Die()
    {
        Debug.Log("[HealthSystem] Die() terpanggil untuk: " + gameObject.name);
        onDeath.Invoke();
        Destroy(gameObject);
    }
}
