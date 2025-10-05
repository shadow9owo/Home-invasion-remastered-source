using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class statloader : MonoBehaviour
{
    private static Text totalkills,totalwins,totaltime;

    private string totalplaytimetext;

    void Start()
    {
        try
        {
            totalplaytimetext = Encryption.EncryptString(PlayerPrefs.GetString("totaltime", ""), globalvars.key);
        }
        catch (System.Exception)
        {
            totalplaytimetext = "0";
        }
        foreach (var item in GetComponentsInChildren<Text>())
        {
            switch (item.name)
            {
                case "totalkillscount":
                    totalkills = item;
                    break;
                case "totalcompletions":
                    totalwins = item;
                    break;
                case "totaltime":
                    totaltime = item;
                    break;
                default:
                    break;
            }
        }
        if (totaltime.text == "")
        {
            totaltime.text = "none";
        }
        else
        {
            totaltime.text = totaltimestr();
        }
        totalkills.text = PlayerPrefs.GetInt("totalkills",0).ToString();
        totalwins.text = PlayerPrefs.GetInt("totalwins", 0).ToString();
    }
    public static void reload()
    {
        totalkills.text = PlayerPrefs.GetInt("totalkills", 0).ToString();
        totalwins.text = PlayerPrefs.GetInt("totalwins", 0).ToString();
    }
    private string totaltimestr()
    {
        long totalplaytime;
        System.Int64.TryParse(totalplaytimetext, out totalplaytime);
        int hours = (int)(totalplaytime / 60);
        int minutes = (int)totalplaytime % 60;
        Debug.Log($"{hours}:{minutes:00}");
        return $"{hours}:{minutes:00}";
    }
}
