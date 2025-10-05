using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using XInputDotNetPure;
using PlayFab.ClientModels;
using PlayFab;
using System;

public class ffaendgameui_script : MonoBehaviour
{
    public Text exp_txt , enemies_killed,exp_earned;
    public Button return_to_lobby;
    public GameObject cursor;
    public RawImage rw;
    private bool iscontrollercon = false;
    private float controllermultiplier = 1.4f;

    private void Start()
    {
        iscontrollercon = XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected;
        globalvars.canmove = false;
        globalvars.canshoot = false;
        globalvars.cantpause = true;

        Time.timeScale = 0;
        cursor.SetActive(false);
        if (!XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            Cursor.visible = true;
        }
        Cursor.lockState = CursorLockMode.None;


        try
        {
            string leaderboardname;
            leaderboardname = "bot_ffa_highest_score";
            var request = new UpdatePlayerStatisticsRequest
            {
                Statistics = new List<StatisticUpdate>
                            {
                                new StatisticUpdate
                                {
                                    StatisticName = leaderboardname,
                                    Value = globalvars.ffascore
                                }
                            }
            };
            if (!anticheat.ischeating())
            {
                PlayFabClientAPI.UpdatePlayerStatistics(request, onleaderboard_update, onerror);
            }
        }
        catch (Exception)
        {

        }

        enemies_killed.text = globalvars.mp_enemieskilled.ToString();
        if (iscontrollercon)
        {
            exp_txt.text = globalvars.mp_exp.ToString() + " * controller bonus";
        }
        else
        {
            exp_txt.text = globalvars.mp_exp.ToString();
        }

        if (PlayerPrefs.GetString("mp_exp","") == "")
        {
            PlayerPrefs.SetString("mp_exp", Encryption.EncryptString(globalvars.mp_exp.ToString(), globalvars.key));
        }else
        {
            int value;
            string tmpstring;

            tmpstring = PlayerPrefs.GetString("mp_exp");
            tmpstring = Encryption.DecryptString(tmpstring, globalvars.key);
            System.Int32.TryParse(tmpstring, out value);

            if (iscontrollercon)
            {
                value = value + (int)System.Math.Round(globalvars.mp_exp * controllermultiplier);
            }else
            {
                value = value + globalvars.mp_exp;
            }

            if (value > 60000 * mp_stats.multiplier)
            {
                if (!settingsachivmentloader.bestrank(1))
                {
                    settingsachivmentloader.bestrank(2);
                }
            }

            PlayerPrefs.SetString("mp_exp", Encryption.EncryptString((value).ToString(), globalvars.key));
        }

        return_to_lobby.onClick.AddListener(() => onclickevent(1));
    }

    void onerror(PlayFabError result)
    {
        Debug.Log(result.GenerateErrorReport());
    }

    void onleaderboard_update(UpdatePlayerStatisticsResult result)
    {
        Debug.Log(result.ToJson());
    }

    private void FixedUpdate()
    {
        if (!XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            Cursor.visible = true;
        }else
        {
            Cursor.visible = false;
        }
    }

    void onclickevent(int e)
    {
        switch (e)
        {
            case 1:
                StartCoroutine(fadein());
                break;
            default:
                break;
        }
    }
    private IEnumerator fadein()
    {
        this.GetComponentInChildren<RawImage>().gameObject.SetActive(false);
        globalvars.botdiff = 0;
        Time.timeScale = 1;
        if (rw != null)
        {
            yield return utils.FadeIn(rw, 1f);
        }
        globalvars.resetvars();
        SceneManager.LoadScene(1);
    }

}
