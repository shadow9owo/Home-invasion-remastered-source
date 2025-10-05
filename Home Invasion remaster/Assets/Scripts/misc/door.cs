using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;
public class door : MonoBehaviour
{
    public RawImage transition;
    public Text message;
    public Vector2 teleportto;
    public bool isunlocked = false;
    public AudioSource doorsfx;
    private GameObject player;

    private bool messageshown = false;
    private bool interactmsgshown = false;

    private bool near = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (player == null)
            {
                player = collision.gameObject;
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
            if (near && isunlocked && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && globalvars.doorinteracttimer <= 0)
            {
                doorsfx.PlayOneShot(doorsfx.clip);
                StartCoroutine(teleport());
            }
            else if (near && !isunlocked && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && globalvars.inventory.Contains(globalvars.items.Doorkey) && globalvars.doorinteracttimer <= 0)
            {
                StartCoroutine(utils.send_notification("The key dosent fit.", message));
                doorsfx.PlayOneShot(doorsfx.clip);
                globalvars.doorinteracttimer = 0.5f;
            }
            else if (near && !isunlocked && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && globalvars.doorinteracttimer <= 0)
            {
                StartCoroutine(utils.send_notification("This door is locked.", message));
                doorsfx.PlayOneShot(doorsfx.clip);
                globalvars.doorinteracttimer = 0.5f;
            }
            else if (near && !messageshown && !interactmsgshown)
            {
                interactmsgshown = true;
                StartCoroutine(utils.send_notification("Press A to try to open this door.", message));
            }
        }
        else
        {
            if (near && isunlocked && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]))
            {
                doorsfx.PlayOneShot(doorsfx.clip);
                StartCoroutine(teleport());
            }
            else if (near && !isunlocked && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && globalvars.inventory.Contains(globalvars.items.Doorkey))
            {
                StartCoroutine(utils.send_notification("The key dosent fit.", message));
                doorsfx.PlayOneShot(doorsfx.clip);
            }
            else if (near && !isunlocked && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]))
            {
                StartCoroutine(utils.send_notification("This door is locked.", message));
                doorsfx.PlayOneShot(doorsfx.clip);
            }
            else if (near && !messageshown && !interactmsgshown)
            {
                interactmsgshown = true;
                StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to try to open this door.", message));
            }
        }
    }

    private IEnumerator teleport()
    {
        globalvars.doorinteracttimer = 1.5f;
        yield return utils.FadeIn(transition, 0.5f);
        player.transform.position = new Vector3(teleportto.x, teleportto.y, player.transform.position.z);
        yield return utils.FadeOut(transition, 0.5f);
    }
}
