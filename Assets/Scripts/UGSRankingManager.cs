
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using UnityEngine;

public class UGSRankingManager : MonoBehaviour
{
    private const string LeaderboardId = "High_Score";

    [Header("UI")]
    [SerializeField] private RankUIManager rankUIManager;

    private bool isInitialized = false;
    private bool isInitializing = false;

    private async void Start()
    {
        await InitializeLeaderboard();
    }

    public async Task InitializeLeaderboard()
    {
        if (isInitialized || isInitializing)
            return;

        isInitializing = true;

        try
        {
            await UGSManager.InitializeAsync();

            isInitialized = true;

            Debug.Log("Leaderboard initialized!");

            await ReloadLeaderboardAsync();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Leaderboard initialization failed: " + e.Message);
        }
        finally
        {
            isInitializing = false;
        }
    }

    public async Task SubmitScoreAsync(int score)
    {
        try
        {
            if (!isInitialized)
                await InitializeLeaderboard();

            if (!isInitialized)
                return;

            await LeaderboardsService.Instance.AddPlayerScoreAsync(
                LeaderboardId,
                score
            );

            Debug.Log("Gold score submitted: " + score);

            await ReloadLeaderboardAsync();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Score submission failed: " + e.Message);
        }
    }

    public async Task ReloadLeaderboardAsync()
    {
        try
        {
            if (!isInitialized)
                return;

            var scores = await LeaderboardsService.Instance.GetScoresAsync(
                LeaderboardId,
                new GetScoresOptions
                {
                    Offset = 0,
                    Limit = 10
                }
            );

            List<PlayerData> playerDatas = new List<PlayerData>();

            foreach (var entry in scores.Results)
            {
                PlayerData data = new PlayerData(
                    entry.Rank + 1,
                    entry.PlayerName,
                    Mathf.RoundToInt((float)entry.Score)
                );

                playerDatas.Add(data);
            }

            if (rankUIManager != null)
            {
                rankUIManager.ShowRanking(playerDatas);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Leaderboard loading failed: " + e.Message);
        }
    }

    [ContextMenu("Reload Leaderboard")]
    private async void ReloadLeaderboard()
    {
        if (!isInitialized)
            await InitializeLeaderboard();
        else
            await ReloadLeaderboardAsync();
    }
    public static UGSRankingManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
}
