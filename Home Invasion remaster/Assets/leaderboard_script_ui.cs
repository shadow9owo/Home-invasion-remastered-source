using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;
using XInputDotNetPure;

public class leaderboard_script_ui : MonoBehaviour
{
    public GameObject botffa_leaderboard, endless_leaderboard,thisui;
    public Button[] btns;

    public Button report;
    private int index = 0;

    private int dpadstate = 0;

    private void Start()
    {
        report.onClick.AddListener(() => Application.OpenURL("mailto:shadowdevreal@protonmail.com"));
        btns[2].onClick.AddListener(() => events(2));
        btns[0].onClick.AddListener(() => events(0));
        btns[1].onClick.AddListener(() => events(1));
    }

    private void OnEnable()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed) { dpadstate = 1; }
        }
    }

    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Left == ButtonState.Pressed && dpadstate == 0)
            {
                btns[index].GetComponentInChildren<Text>().color = new Color(0, 0, 0, .5f);
                index = Mathf.Clamp(index + 1, 0, 1);
                btns[index].GetComponentInChildren<Text>().color = new Color(0, 0, 0, 1f);
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Right == ButtonState.Pressed && dpadstate == 0)
            {
                btns[index].GetComponentInChildren<Text>().color = new Color(0, 0, 0, .5f);
                index = Mathf.Clamp(index - 1, 0, 1);
                btns[index].GetComponentInChildren<Text>().color = new Color(0, 0, 0, 1f);
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && dpadstate == 0)
            {
                dpadstate = 1;
                report.onClick.Invoke();
            }
            if (controllerutils.dpadisreleased() && !controllerutils.controlleranykeypressed())
            {
                dpadstate = 0;
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape) || XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
        {
            globalvars.mp_ui_disabled = false;
            thisui.SetActive(false);
        }
    }

    void events(int types)
    {
        switch (types)
        {
            case 0:
                botffa_leaderboard.SetActive(true);
                endless_leaderboard.SetActive(false);
                break;
            case 1:
                botffa_leaderboard.SetActive(false);
                endless_leaderboard.SetActive(true);
                break;
            case 2:
                globalvars.mp_ui_disabled = false;
                thisui.SetActive(false);
                break;
            default:
                break;
        }
    }
}
