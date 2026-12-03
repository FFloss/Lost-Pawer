
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 100;
    public int maxHealth = 100;

    public void SetHealth(int newHealth)
    {
        health = newHealth;
        maxHealth = newHealth;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // 1 gold for every 10 maximum HP
        int goldReward = Mathf.CeilToInt(maxHealth / 10f);

        if (GoldManager.Instance != null)
        {
            GoldManager.Instance.AddGold(goldReward);
        }

        Destroy(gameObject);
    }
}
