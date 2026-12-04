
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class RankUIManager : MonoBehaviour
{
    [Header("Leaderboard UI")]
    public GameObject rankDataPrefab;
    public Transform rankPanel;

    public List<PlayerData> playerDatas = new List<PlayerData>();

    private List<GameObject> createdPlayerDatas =
        new List<GameObject>();

    public void ShowRanking(List<PlayerData> newPlayerDatas)
    {
        playerDatas = newPlayerDatas;

        ClearRankData();
        SortRankData();
        CreateRankData();
    }

    public void CreateRankData()
    {
        if (rankDataPrefab == null || rankPanel == null)
        {
            Debug.LogError("Leaderboard UI references are missing!");
            return;
        }

        for (int i = 0; i < playerDatas.Count; i++)
        {
            GameObject rankObj = Instantiate(
                rankDataPrefab,
                rankPanel
            );

            RankData rankData = rankObj.GetComponent<RankData>();

            if (rankData != null)
            {
                rankData.playerData = new PlayerData(
                    playerDatas[i].rankNumber,
                    playerDatas[i].playerName,
                    playerDatas[i].playerScore
                );

                rankData.UpdateData();
            }

            createdPlayerDatas.Add(rankObj);
        }
    }

    private void SortRankData()
    {
        playerDatas = playerDatas
            .OrderByDescending(data => data.playerScore)
            .ToList();

        for (int i = 0; i < playerDatas.Count; i++)
        {
            PlayerData data = playerDatas[i];
            data.rankNumber = i + 1;
            playerDatas[i] = data;
        }
    }

    private void ClearRankData()
    {
        foreach (GameObject obj in createdPlayerDatas)
        {
            if (obj != null)
                Destroy(obj);
        }

        createdPlayerDatas.Clear();
    }
}
