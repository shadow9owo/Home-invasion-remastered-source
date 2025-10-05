using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using XInputDotNetPure;
using PlayFab;
using PlayFab.ClientModels;

public class magicdoor : MonoBehaviour
{
    public Text message;
    public AudioSource locked, unlocked;
    private bool near;
    private int buttonstate = 0;
    public RawImage transition;
    public GameObject cursor;

    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && near && buttonstate == 0)
            {
                if (globalvars.mana >= 10000)
                {
                    globalvars.canmove = false;
                    globalvars.cantpause = true;
                    globalvars.canshoot = false;
                    cursor.SetActive(false);
                    try
                    {
                        string leaderboardname;
                        leaderboardname = "endless_mode_totalkill";
                        var request = new UpdatePlayerStatisticsRequest
                        {
                            Statistics = new List<StatisticUpdate>
                            {
                                new StatisticUpdate
                                {
                                    StatisticName = leaderboardname,
                                    Value = globalvars.kills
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
                    unlocked.Play();
                    settingsachivmentloader.endlessbeat(2);
                    StartCoroutine(loadout());
                }
                else
                {
                    locked.Play();
                }
                buttonstate = 1;
            }
            else if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
                buttonstate = 0;
            }
        }
        else
        {
            if (Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && near)
            {
                if (globalvars.mana >= 10000)
                {
                    globalvars.canmove = false;
                    globalvars.cantpause = true;
                    globalvars.canshoot = false;
                    cursor.SetActive(false);
                    try
                    {
                        string leaderboardname;
                        leaderboardname = "endless_mode_totalkill";
                        var request = new UpdatePlayerStatisticsRequest
                        {
                            Statistics = new List<StatisticUpdate>
                            {
                                new StatisticUpdate
                                {
                                    StatisticName = leaderboardname,
                                    Value = globalvars.kills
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
                    unlocked.Play();
                    settingsachivmentloader.endlessbeat(2);
                    StartCoroutine(loadout());
                }
                else
                {
                    locked.Play();
                }
            }
        }
    }

    void onerror(PlayFabError result)
    {
        Debug.Log(result.GenerateErrorReport());
    }

    void onleaderboard_update(UpdatePlayerStatisticsResult result)
    {
        Debug.Log(result.ToJson());
    }

    IEnumerator loadout()
    {
        yield return StartCoroutine(utils.FadeIn(transition, 0.5f));
        cursor.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = true;
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                if (globalvars.mana >= 10000)
                {
                    StartCoroutine(utils.send_notification("Press A to use the door.", message));
                }
                else if (globalvars.mana < 10000)
                {
                    StartCoroutine(utils.send_notification("You need 10,000 mana to use the door.", message));
                }
            }
            else
            {
                if (globalvars.mana >= 10000)
                {
                    StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to use the door.", message));
                }
                else if (globalvars.mana < 10000)
                {
                    StartCoroutine(utils.send_notification("You need 10,000 mana to use the door.", message));
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = false;
        }
    }
}
