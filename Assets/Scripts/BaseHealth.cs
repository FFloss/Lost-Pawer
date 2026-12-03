
using UnityEngine;
using TMPro;

public class BaseHealth : MonoBehaviour
{
    public int maxHealth = 1000;
    public int health = 1000;

    [Header("UI")]
    public TMP_Text healthText;
    public GameObject loseScreen;
    public TMP_Text totalGoldText;

    private bool isDestroyed = false;

    void Start()
    {
        health = maxHealth;

        if (loseScreen != null)
            loseScreen.SetActive(false);

        UpdateHealthText();
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed) return;

        health -= damage;
        health = Mathf.Max(health, 0);

        UpdateHealthText();

        if (health <= 0)
        {
            PlayerLose();
        }
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "HP :"+ health + " / " + maxHealth;
        }
    }


    void PlayerLose()
    {
        isDestroyed = true;

        if (loseScreen != null)
            loseScreen.SetActive(true);

        if (totalGoldText != null &&
            GoldManager.Instance != null)
        {
            totalGoldText.text =
                "Total Gold Collected: " +
                GoldManager.Instance.totalGoldCollected;
        }

        Time.timeScale = 0f;
    }

}
