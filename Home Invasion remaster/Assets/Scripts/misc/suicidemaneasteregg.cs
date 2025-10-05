using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class suicidemaneasteregg : MonoBehaviour
{
    public Text dialoguetxtui;

    public GameObject[] characterfaces;

    public GameObject dialoguegameobject;

    public Text message;

    private Text smalltext;

    private bool near = false;

    private bool interacted = false;

    private int btnstate = 0;

    private void Start()
    {
        foreach (Text a in message.GetComponentsInChildren<Text>())
        {
            if (a.name == "small_message")
            {
                smalltext = a;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = true;
            if (!interacted)
            {
                if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
                {
                    StartCoroutine(utils.send_notification("A to inspect the body", message));
                }
                else
                {
                    StartCoroutine(utils.send_notification("E to inspect the body", message));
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
    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && !interacted && near && btnstate == 0)
            {
                if (globalvars.suicideman)
                {
                    string[] arr = {
                        "Wait is that a dead body?",
                        "huh it must be the detective that the newspaper talked about i guess",
                        "i gotta get out of here"
                    };

                    interacted = true;
                    StartCoroutine(dialoguesystem.dialogue(arr,0.2f,dialoguetxtui, characterfaces, dialoguegameobject));
                    if (settingsachivmentloader.suicideman(1) != true)
                    {
                        settingsachivmentloader.suicideman(2);
                        StartCoroutine(utils.send_notification("achievement unlocked\n[suicideman]", smalltext));
                    }
                }else
                {
                    string[] arr = {
                        "Weird.",
                    };

                    interacted = true;
                    StartCoroutine(dialoguesystem.dialogue(arr, 0.2f, dialoguetxtui, characterfaces, dialoguegameobject));
                }
                btnstate = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
                btnstate = 0;
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.E) && !interacted && near)
            {
                if (globalvars.suicideman)
                {
                    interacted = true;
                    string[] arr = {
                        "Wait is that a dead body?",
                        "huh it must be the detective that the newspaper talked about i guess",
                        "i gotta get out of here"
                    };

                    StartCoroutine(dialoguesystem.dialogue(arr, 0.2f, dialoguetxtui, characterfaces, dialoguegameobject));
                    if (settingsachivmentloader.suicideman(1) != true)
                    {
                        settingsachivmentloader.suicideman(2);
                        StartCoroutine(utils.send_notification("achievement unlocked\n[suicideman]", smalltext));
                    }
                }
                else
                {
                    string[] arr = {
                        "Weird.",
                    };

                    interacted = true;
                    StartCoroutine(dialoguesystem.dialogue(arr, 0.2f, dialoguetxtui, characterfaces, dialoguegameobject));
                }
            }
        }
    }
}
