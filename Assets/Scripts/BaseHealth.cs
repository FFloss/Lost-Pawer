using UnityEngine;
using TMPro;
using Unity.Services.Leaderboards;

public class BaseHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int health = 100;

    [Header("UI")]
    public TMP_Text healthText;
    public GameObject loseScreen;
    public TMP_Text totalGoldText;

    [Header("Leaderboard")]
    public string leaderboardId = "High_Score";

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
            healthText.text = "HP :" + health + " / " + maxHealth;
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
            totalGoldText.text = "Total Gold Collected: " + totalGold;
        }

        Time.timeScale = 0f;

        try
        {
            await UGSManager.InitializeAsync();
            await LeaderboardsService.Instance.AddPlayerScoreAsync(leaderboardId, totalGold);
            Debug.Log("Submitted gold score from gameplay scene: " + totalGold);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to submit gold score: " + e.Message);
        }
    }
}