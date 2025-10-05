using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Net;
using System.Net.Sockets;
using Newtonsoft.Json;
using System.Threading;
using XInputDotNetPure;

public class mainmenu_mp_ui : MonoBehaviour
{
    private bool is_mp_developed = false;

    public GameObject ui;

    public Toggle lan;
    public Button host, join, hideui;

    private bool validating;
    private float timer1 = 0;

    private void Start()
    {
        hideui.onClick.AddListener(() => clickevents(1));
        if (!is_mp_developed) return;
    }

    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) { ui.SetActive(false); }
        }else
        {
            if (Input.GetKeyDown((KeyCode)globalvars.keybinds[9])) { ui.SetActive(false); }
        }
    }

    public void clickevents(int e)
    {
        switch (e)
        {
            case 1:
                uicontrollerbrowse.disabled = false;
                ui.SetActive(false);
                break;
            case 2:
                if (validating)
                {
                    break;
                }
                switch (lan.isOn)
                {
                    case true:
                        //globalvars.mp_lan_ip = ipstring;
                        SceneManager.LoadScene(6);
                        break;
                    case false:
                        //globalvars.mp_lan_ip = ipstring;
                        SceneManager.LoadScene(6);
                        break;
                    default:
                        break;
                }
                break;
            case 3:
                //globalvars.mp_lan_ip = ipstring;
                break;
            default:
                break;
        }
    }
}
