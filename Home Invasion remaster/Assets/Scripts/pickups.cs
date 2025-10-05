using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using XInputDotNetPure;

public class pickups : MonoBehaviour
{
    public GameObject cursor;
    private bool pickedup = false;
    public Text messagetext;

    private bool dontplayagain = false;

    private bool near = false;
    public int type;
    public GameObject newspapergui;
    public AudioSource pickup;
    public GameObject gunpickupcutscene;
    private VideoPlayer vidplay;
    public bool tutorial = false;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Player" && !pickedup)
        {
            near = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = true;
            if (!pickedup)
            {
                if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
                {
                    switch (type)
                    {
                        case 1:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press A to pickup the Glock.", messagetext));
                            break;
                        case 2:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press A to pickup the Shotgun.", messagetext));
                            break;
                        case 4:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press A to read this newspaper.", messagetext));
                            break;
                        case 5:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press A to pickup the Key.", messagetext));
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (type)
                    {
                        case 1:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to pickup the Glock.", messagetext));
                            break;
                        case 2:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to pickup the Shotgun.", messagetext));
                            break;
                        case 4:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to read this newspaper.", messagetext));
                            break;
                        case 5:
                            if (pickedup)
                            {
                                break;
                            }
                            StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to pickup the Key.", messagetext));
                            break;
                        default:
                            break;
                    }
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

    private void LateUpdate()
    {
        if (gunpickupcutscene != null)
        {
            vidplay = gunpickupcutscene.GetComponent<VideoPlayer>();
            if (gunpickupcutscene.activeSelf && !vidplay.isPlaying)
            {
                cursor.SetActive(true);
                gunpickupcutscene.SetActive(false);
                globalvars.canmove = true;
                globalvars.cantpause = false;
                messagetext.color = new Color(messagetext.color.r, messagetext.color.b, messagetext.color.g, 0);
                if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
                {
                    switch (type)
                    {
                        case 1:
                            globalvars.inventory.Add(globalvars.items.Glock);
                            this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                            StartCoroutine(utils.send_notification("press X to switch weapons.", messagetext));
                            break;
                        case 2:
                            globalvars.inventory.Add(globalvars.items.Shotgun);
                            this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (type)
                    {
                        case 1:
                            globalvars.inventory.Add(globalvars.items.Glock);
                            this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                            StartCoroutine(utils.send_notification("press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[7]) + " to switch weapons.", messagetext));
                            break;
                        case 2:
                            globalvars.inventory.Add(globalvars.items.Shotgun);
                            this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                            break;
                        default:
                            break;
                    }
                }
            }
        }else if (gunpickupcutscene == null && near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && !pickedup)
        {
            if (SceneManager.GetActiveScene().buildIndex == 8)
            {
                globalvars.tutorialgunpickedup = true;
            }
            cursor.SetActive(true);
            globalvars.canmove = true;
            globalvars.cantpause = false;
            messagetext.color = new Color(messagetext.color.r, messagetext.color.b, messagetext.color.g, 0);
            if (GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                switch (type)
                {
                    case 1:
                        globalvars.inventory.Add(globalvars.items.Glock);
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                        StartCoroutine(utils.send_notification("press X to switch weapons.", messagetext));
                        break;
                    case 2:
                        globalvars.inventory.Add(globalvars.items.Shotgun);
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (type)
                {
                    case 1:
                        globalvars.inventory.Add(globalvars.items.Glock);
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                        StartCoroutine(utils.send_notification("press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[7]) + " to switch weapons.", messagetext));
                        break;
                    case 2:
                        globalvars.inventory.Add(globalvars.items.Shotgun);
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                        break;
                    default:
                        break;
                }
            }
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (SceneManager.GetActiveScene().buildIndex == 8)
            {
                globalvars.tutorialgunpickedup = true;
                return;
            }
            switch (type)
            {
                case 1: //gun
                    if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && !pickedup)
                    {
                        if (pickup != null)
                        {
                            if (gunpickupcutscene != null && !dontplayagain)
                            {
                                pickup.Play();
                                pickedup = true;
                                dontplayagain = true;
                                cursor.SetActive(false);
                                gunpickupcutscene.SetActive(true);
                                globalvars.canmove = false;
                                globalvars.cantpause = true;
                            }
                            else
                            {
                                this.GetComponent<SpriteRenderer>().enabled = false;
                            }
                        }
                        pickedup = true;
                    }
                    break;
                case 2:
                    if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && !pickedup)
                    {
                        if (pickup != null)
                        {
                            globalvars.inventory.Add(globalvars.items.Shotgun);
                            if (gunpickupcutscene != null && !dontplayagain)
                            {
                                pickup.Play();
                                pickedup = true;
                                dontplayagain = true;
                                cursor.SetActive(false);
                                gunpickupcutscene.SetActive(true);
                                globalvars.canmove = false;
                                globalvars.cantpause = true;
                            }
                            else
                            {
                                this.GetComponent<SpriteRenderer>().enabled = false;
                            }
                        }
                        pickedup = true;
                    }
                    break;
                case 4:
                    if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && !pickedup && globalvars.uiopennclosetimer <= 0)
                    {
                        cursor.SetActive(false);
                        if (pickup != null)
                        {
                            pickup.Play();
                        }
                        globalvars.cantpause = true;
                        pickedup = true;
                        if (newspapergui.name == "newspaper2")
                        {
                            globalvars.suicideman = true;
                        }
                        globalvars.newspaperspickedup = globalvars.newspaperspickedup + 1;
                        newspapergui.SetActive(true);
                        if (!settingsachivmentloader.readallaboutit(1) && globalvars.newspaperspickedup >= 5)
                        {
                            settingsachivmentloader.readallaboutit(2);
                        }
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                        globalvars.uiopennclosetimer = 0.5f;
                    }
                    break;
                case 5:
                    if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && !pickedup)
                    {
                        if (pickup != null)
                        {
                            pickup.Play();
                        }
                        pickedup = true;
                        globalvars.keystats = 2;
                        globalvars.inventory.Add(globalvars.items.Doorkey);
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    }
                    break;
                default:
                    break;
            }
        }
        else
        {
            switch (type)
            {
                case 1: //gun
                    if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && !pickedup)
                    {
                        if (pickup != null)
                        {
                            if (gunpickupcutscene != null && !dontplayagain)
                            {
                                pickup.Play();
                                pickedup = true;
                                dontplayagain = true;
                                cursor.SetActive(false);
                                gunpickupcutscene.SetActive(true);
                                globalvars.canmove = false;
                                globalvars.cantpause = true;
                            }
                            else
                            {
                                this.GetComponent<SpriteRenderer>().enabled = false;
                            }
                        }
                        pickedup = true;
                    }
                    break;
                case 2:
                    if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && !pickedup)
                    {
                        if (pickup != null)
                        {
                            globalvars.inventory.Add(globalvars.items.Shotgun);
                            if (gunpickupcutscene != null && !dontplayagain)
                            {
                                pickup.Play();
                                pickedup = true;
                                dontplayagain = true;
                                cursor.SetActive(false);
                                gunpickupcutscene.SetActive(true);
                                globalvars.canmove = false;
                                globalvars.cantpause = true;
                            }
                            else
                            {
                                this.GetComponent<SpriteRenderer>().enabled = false;
                            }
                        }
                        pickedup = true;
                    }
                    break;
                case 4:
                    if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && !pickedup)
                    {
                        cursor.SetActive(false);
                        if (pickup != null)
                        {
                            pickup.Play();
                        }
                        globalvars.cantpause = true;
                        pickedup = true;
                        if (newspapergui.name == "newspaper2")
                        {
                            globalvars.suicideman = true;
                        }
                        globalvars.newspaperspickedup = globalvars.newspaperspickedup + 1;
                        newspapergui.SetActive(true);
                        if (!settingsachivmentloader.readallaboutit(1) && globalvars.newspaperspickedup >= 5)
                        {
                            settingsachivmentloader.readallaboutit(2);
                        }
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    }
                    break;
                case 5:
                    if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && !pickedup)
                    {
                        if (pickup != null)
                        {
                            pickup.Play();
                        }
                        pickedup = true;
                        globalvars.keystats = 2;
                        globalvars.inventory.Add(globalvars.items.Doorkey);
                        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
