using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class PlayerData
{
    public int rankNumber;
    public string playerName;
    public int playerScore;

    public PlayerData(
        int rankNumber,
        string playerName,
        int playerScore)
    {
        this.rankNumber = rankNumber;
        this.playerName = playerName;
        this.playerScore = playerScore;
    }
}


public class RankData : MonoBehaviour
{
    public PlayerData playerData;

    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text scoreText;

    [ContextMenu("Update Data")]
    public void UpdateData()
    {

        rankText.text = playerData.rankNumber.ToString();
        playerNameText.text = playerData.playerName;
        scoreText.text = playerData.playerScore.ToString("0");
    }
}
