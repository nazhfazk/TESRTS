using UnityEngine;

public class UnitStats : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public float currentHealth;
    private HealthBar healthBar;

    public enum MovementType { Ground, Water, Air }
    public MovementType movementType;

    void Start()
    {
        currentHealth = maxHealth;
        GameObject hpBar = new GameObject("HealthBar");
        hpBar.transform.SetParent(transform);
        healthBar = hpBar.AddComponent<HealthBar>();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth, maxHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}