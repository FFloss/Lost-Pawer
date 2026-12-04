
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

    [Header("Leaderboard")]
    public UGSRankingManager rankingManager;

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



    async void PlayerLose()
    {
        isDestroyed = true;

        if (loseScreen != null)
            loseScreen.SetActive(true);

        int totalGold = 0;

        if (GoldManager.Instance != null)
        {
            totalGold = GoldManager.Instance.totalGoldCollected;
        }

        if (totalGoldText != null)
        {
            totalGoldText.text =
                "Total Gold Collected: " + totalGold;
        }

        Time.timeScale = 0f;

        if (rankingManager != null)
        {
            await rankingManager.SubmitScoreAsync(totalGold);
        }
    }


}
