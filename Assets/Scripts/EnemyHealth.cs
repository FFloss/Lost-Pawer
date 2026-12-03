
using UnityEngine;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    public int health = 100;
    public int maxHealth = 100;

    [Header("Health UI")]
    public TMP_Text healthText;

    void Start()
    {
        UpdateHealthText();
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = health + " / " + maxHealth;
        }
    }

    public void SetHealth(int newHealth)
    {
        health = newHealth;
        maxHealth = newHealth;

        UpdateHealthText();
    }
    private void OnCollisionEnter(Collision collision)
    {
        BaseHealth baseHealth = collision.gameObject.GetComponent<BaseHealth>();

        if (baseHealth != null)
        {
            // Damage base based on remaining enemy HP
            baseHealth.TakeDamage(health);

            // Destroy enemy after reaching base
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        UpdateHealthText();

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        int goldReward = Mathf.CeilToInt(maxHealth / 1f);

        if (GoldManager.Instance != null)
        {
            GoldManager.Instance.AddGold(goldReward);
        }

        Destroy(gameObject);
    }
}
