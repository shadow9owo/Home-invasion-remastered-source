using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;

public class playfabmanager : MonoBehaviour
{
    private void Start()
    {
        Login();
    }

    void Login()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true,
            InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
            {
                GetPlayerProfile = true
            }
        };
        PlayFabClientAPI.LoginWithCustomID(request , onsuccess, onerror);
    }

    void onsuccess(LoginResult result)
    {
        Debug.Log(result.ToJson());
        string name = null;
        if (result.InfoResultPayload.PlayerProfile != null) 
        {
            name = result.InfoResultPayload.PlayerProfile.DisplayName;
            globalvars.username = name;
        }
    }

    void onerror(PlayFabError result)
    {
        Debug.Log(result.GenerateErrorReport());
    }

    public void sendleaderboard(int score,int leaderboardtype)
    {
        string leaderboardname;
        switch (leaderboardtype)
        {
            case 0:
                leaderboardname = "bot_ffa_highest_score";
                break;
            case 1:
                leaderboardname = "endless_mode_totalkill";
                break;
            default:
                return;
        }
        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate>
            {
                new StatisticUpdate
                {
                    StatisticName = leaderboardname,
                    Value = score
                }
            }
        };
        PlayFabClientAPI.UpdatePlayerStatistics(request, onleaderboard_update, onerror);
    }

    void onleaderboard_update(UpdatePlayerStatisticsResult result)
    {
        Debug.Log(result.ToJson());
    }

    void onleaderboardget(GetLeaderboardResult result)
    {
        foreach (var item in result.Leaderboard)
        {
            Debug.Log(item.Position + " " + item.DisplayName + " " + item.StatValue);
        }
    }


    public void getleaderboard(int leaderboardtype)
    {
        string leaderboardname;
        switch (leaderboardtype)
        {
            case 0:
                leaderboardname = "bot_ffa_highest_score";
                break;
            case 1:
                leaderboardname = "endless_mode_totalkill";
                break;
            default:
                return;
        }
        var request = new GetLeaderboardRequest
        {
            StatisticName = leaderboardname,
            StartPosition = 0,
            MaxResultsCount = 10
        };
        PlayFabClientAPI.GetLeaderboard(request,onleaderboardget, onerror);
    }
}
