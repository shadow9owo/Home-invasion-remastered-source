using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class shoptrigger : MonoBehaviour
{
    private bool near = false;
    public Text message;
    public GameObject shopui;
    public GameObject cursor;
    private int buttonstate = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                StartCoroutine(utils.send_notification("Press A to open the shop.", message));
            }
            else
            {
                StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to open the shop.", message));
            }
            near = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = false;
        }
    }

    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && buttonstate == 0 && !shopui.activeSelf)
            {
                globalvars.canmove = false;
                globalvars.cantpause = true;
                cursor.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = false;
                shopui.SetActive(true);
                buttonstate = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
                buttonstate = 0;
            }
        }
        else
        {
            if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]))
            {
                globalvars.canmove = false;
                globalvars.cantpause = true;
                cursor.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                shopui.SetActive(true);
            }
        }
    }

}
