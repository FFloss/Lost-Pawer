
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
        int goldReward = Mathf.CeilToInt(maxHealth / 1f);

        if (GoldManager.Instance != null)
        {
            GoldManager.Instance.AddGold(goldReward);
        }

        Destroy(gameObject);
    }
}
