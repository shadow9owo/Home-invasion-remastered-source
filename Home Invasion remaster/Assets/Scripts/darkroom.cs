using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class darkroom : MonoBehaviour
{
    public RawImage transition;

    public Vector2 teleportto;

    private bool near;

    public Text messagetext;

    private GameObject player;

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = true;
            if (player == null)
            {
                if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
                {
                    StartCoroutine(utils.send_notification("Press A to crawl through this crack wall.", messagetext));
                }
                else
                {
                    StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to crawl through this crack wall.", messagetext));
                }
                player = collision.gameObject;
            }
        }
    }
    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && globalvars.doorinteracttimer <= 0)
            {
                StartCoroutine(teleport());
            }
        }
        else
        {
            if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]))
            {
                StartCoroutine(teleport());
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
