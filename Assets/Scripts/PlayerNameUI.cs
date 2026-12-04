using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Threading.Tasks;

public class PlayerNameUI : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField nameInput;
    public Button saveButton;
    public TMP_Text statusText;
    public GameObject signinPanel;

    private const string HasSetNameKey = "HasSetPlayerName";
    private bool isSaving = false;

    async void Start()
    {
        saveButton.interactable = false;

        bool alreadyCompletedLocally = PlayerPrefs.GetInt(HasSetNameKey, 0) == 1;
        if (alreadyCompletedLocally && signinPanel != null)
        {
            signinPanel.SetActive(false);
        }

        try
        {
            await UGSManager.InitializeAsync();

            string savedName = UGSManager.PlayerName;

            if (!string.IsNullOrEmpty(savedName))
            {
                nameInput.text = savedName;

                if (statusText != null)
                    statusText.text = "Username: " + savedName;

                if (signinPanel != null)
                    signinPanel.SetActive(false);
            }
            else
            {
                if (statusText != null)
                    statusText.text = "Username: ";

                if (!alreadyCompletedLocally && signinPanel != null)
                    signinPanel.SetActive(true);
            }

            saveButton.interactable = true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Authentication failed: " + e.Message);

            if (statusText != null)
                statusText.text = "Connection failed. Try again.";

            saveButton.interactable = true;
        }
    }

    public async void SavePlayerName()
    {
        if (isSaving)
            return;

        string playerName = nameInput.text.Trim();

        if (string.IsNullOrEmpty(playerName))
        {
            statusText.text = "Please enter a name!";
            return;
        }

        isSaving = true;
        saveButton.interactable = false;

        try
        {
            await UGSManager.InitializeAsync();

            await UGSManager.SetPlayerNameAsync(playerName);

            int initialGold = GoldManager.Instance != null ? GoldManager.Instance.totalGoldCollected : 0;

            if (UGSRankingManager.Instance != null)
            {
                await UGSRankingManager.Instance.SubmitScoreAsync(initialGold);
            }
            else
            {
                await Unity.Services.Leaderboards.LeaderboardsService.Instance.AddPlayerScoreAsync(
                    "High_Score",
                    initialGold
                );
            }

            PlayerPrefs.SetInt(HasSetNameKey, 1);
            PlayerPrefs.Save();

            if (statusText != null)
                statusText.text = "Welcome, " + UGSManager.PlayerName + "!";

            Debug.Log("Player name saved: " + UGSManager.PlayerName);

            if (signinPanel != null)
                signinPanel.SetActive(false);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save player name: " + e.Message);

            if (statusText != null)
                statusText.text = "Could not save name. Try again.";
        }
        finally
        {
            isSaving = false;
            saveButton.interactable = true;
        }

    }

    // Optional: call from a "Reset / Change Name" button if you want to test or let players edit
    public void ResetSigninPrompt()
    {
        PlayerPrefs.DeleteKey(HasSetNameKey);
        PlayerPrefs.Save();

        if (signinPanel != null)
            signinPanel.SetActive(true);
    }
}