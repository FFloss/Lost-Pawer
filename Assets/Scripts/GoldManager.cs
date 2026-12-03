
using UnityEngine;
using TMPro;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance;

    public int gold = 250;

    public int totalGoldCollected = 0;

    public TMP_Text goldText;

    void Awake()
    {
        Instance = this;
        UpdateGoldUI();
    }

    public void AddGold(int amount)
    {
        gold += amount;

        totalGoldCollected += amount;

        UpdateGoldUI();

        Debug.Log("Earned " + amount +
                  " Gold! Total: " + gold);
    }

    public bool SpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;
        UpdateGoldUI();

        return true;
    }

    void UpdateGoldUI()
    {
        if (goldText != null)
        {
            goldText.text = "Gold: " + gold;
        }
    }
}
