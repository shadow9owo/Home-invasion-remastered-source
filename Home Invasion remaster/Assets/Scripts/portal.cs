using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using XInputDotNetPure;

public class portal : MonoBehaviour
{
    public RawImage transition;

    public AudioSource dooropensfx;

    public AudioSource doorlocked;

    public bool finaldoor = false;

    public Vector2 teleportto;

    private bool near;

    public GameObject cursor;

    public Text messagetext;

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        near = true;
        if (finaldoor)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                if (globalvars.inventory.Contains(globalvars.items.Doorkey) && collision.tag == "Player")
                {
                    StartCoroutine(utils.send_notification("Press A to interact with this door.", messagetext));
                }
                else if (collision.tag == "Player")
                {
                    globalvars.keystats = 1;
                    doorlocked.Play();
                    StartCoroutine(utils.send_notification("Its locked i need to find a key.", messagetext));
                }
            }
            else
            {
                if (globalvars.inventory.Contains(globalvars.items.Doorkey) && collision.tag == "Player")
                {
                    StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to interact with this door.", messagetext));
                }
                else if (collision.tag == "Player")
                {
                    globalvars.keystats = 1;
                    doorlocked.Play();
                    StartCoroutine(utils.send_notification("Its locked i need to find a key.", messagetext));
                }
            }
        }
        else
        {
            if (collision.tag == "Player")
            {
                StartCoroutine(teleport(collision.gameObject));
            }
        }
    }

    private IEnumerator teleport(GameObject collision)
    {
        yield return StartCoroutine(utils.FadeIn(transition, 0.5f));
        collision.transform.position = new Vector3(teleportto.x, teleportto.y, collision.transform.position.z);
        yield return new WaitForSeconds(0.1f);
        yield return StartCoroutine(utils.FadeOut(transition, 0.5f));
    }

    void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && globalvars.inventory.Contains(globalvars.items.Doorkey))
            {
                globalvars.canmove = false;
                PlayerPrefs.SetInt("totalwins", PlayerPrefs.GetInt("totalwins", 0) + 1);
                if (globalvars.newspaperspickedup >= 5)
                {
                    cursor.SetActive(false);
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;

                    try
                    {
                        if (!settingsachivmentloader.goodend(1))
                        {
                            settingsachivmentloader.goodend(2);
                        }
                    }
                    catch { }
                    globalvars.resetvars();
                    SceneManager.LoadScene(3);
                }
                else
                {
                    try
                    {
                        if (!settingsachivmentloader.badend(1))
                        {
                            settingsachivmentloader.badend(2);
                        }
                    }
                    catch { }
                    globalvars.resetvars();
                    SceneManager.LoadScene(4);
                }
            }
        }
        else
        {
            if (near && Input.GetKey((KeyCode)globalvars.keybinds[4]) && globalvars.inventory.Contains(globalvars.items.Doorkey))
            {
                globalvars.canmove = false;
                PlayerPrefs.SetInt("totalwins", PlayerPrefs.GetInt("totalwins", 0) + 1);
                if (globalvars.newspaperspickedup >= 5)
                {
                    cursor.SetActive(false);
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;

                    try
                    {
                        if (!settingsachivmentloader.goodend(1))
                        {
                            settingsachivmentloader.goodend(2);
                        }
                    }
                    catch { }
                    globalvars.resetvars();
                    SceneManager.LoadScene(3);
                }
                else
                {
                    try
                    {
                        if (!settingsachivmentloader.badend(1))
                        {
                            settingsachivmentloader.badend(2);
                        }
                    }
                    catch { }
                    globalvars.resetvars();
                    SceneManager.LoadScene(4);
                }
            }
        }
    }
}
