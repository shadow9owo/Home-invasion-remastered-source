using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class vendingmachinebreaker : MonoBehaviour
{
    public Text message;
    public Sprite brokenvending;
    private SpriteRenderer spriterender;

    public AudioSource soda;

    private bool used = false;

    private bool hitted = false;
    private bool near;
    private bool interactionmsgshowed = false;

    void Start()
    {
        spriterender = this.GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "bullet" && !hitted)
        {
            hitted = true;
            spriterender.sprite = brokenvending;
        }
    }

    void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (near && !interactionmsgshowed)
            {
                StartCoroutine(utils.send_notification("Press A to inspect", message));
                interactionmsgshowed = true;
            }
            else if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && hitted)
            {
                StartCoroutine(utils.send_notification("It looks like it has bullet holes in it.", message));
            }
            else if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && !hitted && !used)
            {
                if (globalvars.health + 20 > 100)
                {
                    StartCoroutine(utils.send_notification("I am not thirsty.", message));
                }
                else
                {
                    globalvars.health = globalvars.health + 20;
                    globalvars.stamina = 1.2f;
                    globalvars.stamina_boost = true;
                    used = true;
                    StartCoroutine(utils.send_notification("You have bought a soda. +20hp", message));
                    soda.Play();
                }
            }
        }
        else
        {
            if (near && !interactionmsgshowed)
            {
                StartCoroutine(utils.send_notification("Press " + Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to inspect", message));
                interactionmsgshowed = true;
            }
            else if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && hitted)
            {
                StartCoroutine(utils.send_notification("It looks like it has bullet holes in it.", message));
            }
            else if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && !hitted && !used)
            {
                if (globalvars.health + 20 > 100)
                {
                    StartCoroutine(utils.send_notification("I am not thirsty.", message));
                }
                else
                {
                    globalvars.health = globalvars.health + 20;
                    used = true;
                    StartCoroutine(utils.send_notification("You have bought a soda. +20hp", message));
                    soda.Play();
                }
            }
        }
    }
}
