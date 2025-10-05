using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;

public class leaderboard_loader : MonoBehaviour
{
    public Text[] leaderboard_data;
    private List<string> leaderboardtxt = new List<string>();

    public int type;
    private int index = 0;

    private void Start()
    {
        getleaderboard(type);
    }

    private void OnEnable()
    {
        getleaderboard(type);
    }

    void onleaderboardget(GetLeaderboardResult result)
    {
        index = 0;
        foreach (var item in result.Leaderboard)
        {
            leaderboardtxt.Add(item.Position + 1 + $" : " + item.DisplayName + $" ({Encryption.XorEncryptDecrypt(item.PlayFabId.Substring(0, 5), item.DisplayName)}) : " + item.StatValue);
            Debug.Log(item.Position + 1 + $" : " + item.DisplayName + $" ({Encryption.XorEncryptDecrypt(item.PlayFabId.Substring(0, 5), item.DisplayName)}) : " + item.StatValue);
        }
        foreach (var item in leaderboardtxt.ToArray())
        {
            leaderboard_data[index].text = item.ToString();
            index = index + 1;
        }
        leaderboardtxt.Clear();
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
            MaxResultsCount = 7
        };
        PlayFabClientAPI.GetLeaderboard(request, onleaderboardget, onerror);
    }
    void onerror(PlayFabError result)
    {
        Debug.Log(result.GenerateErrorReport());
    }
}
