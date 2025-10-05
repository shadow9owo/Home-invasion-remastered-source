using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class tutorialscript : MonoBehaviour
{
    private int tutorial_stage = 1;
    public Text messagetxt;
    private double runtimer = 3;
    public GameObject player;
    private Rigidbody2D rb;
    public GameObject guns;
    public GameObject enddoor;
    public GameObject gun_glock;
    public Text bulletcount;

    private string keybindsstr()
    {
        //wasd
        return System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[0]) + System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[2]) + System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[1]) + System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[3]);
    }

    private void Start()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            switch (tutorial_stage)
            {
                case 1:
                    messagetxt.text = "use the left analog trigger to move";
                    break;
                default:
                    break;
            }
        }
        else
        {
            switch (tutorial_stage)
            {
                case 1:
                    messagetxt.text = $"move using {keybindsstr()}";
                    break;
                default:
                    break;
            }
        }
        rb = player.GetComponent<Rigidbody2D>();
    }

    private void PICKUPGUN()
    {
        bulletcount.transform.parent.gameObject.SetActive(true);
        globalvars.canshoot = true;
        globalvars.tempeqgun = 1;
        gun_glock.SetActive(true);
    }

    private void Update()
    {
        Debug.Log(globalvars.tutorialgunpickedup);
        Debug.Log(globalvars.tutorialgunshoot);
        messagetxt.color = new Color(messagetxt.color.r, messagetxt.color.g, messagetxt.color.b, 1);
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            switch (tutorial_stage)
            {
                case 1:
                    if (rb.velocity != Vector2.zero)
                    {
                        tutorial_stage = tutorial_stage + 1;
                        messagetxt.text = $"Sprint using LB for {runtimer:N2}S";
                    }
                    break;
                case 2:
                    if (globalvars.isrunning)
                    {
                        if (runtimer < 0)
                        {
                            tutorial_stage = tutorial_stage + 1;
                            guns.SetActive(true);
                            messagetxt.text = $"Go and pickup any gun by walking up to it and pressing A";
                        }
                        else
                        {
                            runtimer = runtimer - Time.deltaTime;
                            messagetxt.text = $"Sprint using LB for {runtimer:N2}S";
                        }
                    }
                    break;
                case 3:
                    if (globalvars.tutorialgunpickedup)
                    {
                        tutorial_stage = tutorial_stage + 1;
                        PICKUPGUN();
                    }
                    break;
                case 4:
                    if (globalvars.tutorialgunshoot)
                    {
                        enddoor.SetActive(true);
                        tutorial_stage = tutorial_stage + 1;
                        messagetxt.text = $"Now you can go and exit the tutorial by interacting with the exit using the interact button aka A";
                    }else
                    {
                        messagetxt.text = $"You can shoot by using RT";
                    }
                    break;
                default:
                    break;
            }
        }else
        {
            switch (tutorial_stage)
            {
                case 1:
                    if (rb.velocity != Vector2.zero)
                    {
                        tutorial_stage = tutorial_stage + 1;
                        messagetxt.text = $"Sprint using {System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[6])} for {runtimer:N2}S";
                    }
                    break;
                case 2:
                    if (globalvars.isrunning)
                    {
                        if (runtimer < 0)
                        {
                            tutorial_stage = tutorial_stage + 1;
                            guns.SetActive(true);
                            messagetxt.text = $"Go and pickup any gun by walking up to it and pressing {System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[4])}";
                        }
                        else
                        {
                            runtimer = runtimer - Time.deltaTime;
                            messagetxt.text = $"Sprint using {System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[6])} for {runtimer:N2}S";
                        }
                    }
                    break;
                case 3:
                    if (globalvars.tutorialgunpickedup)
                    {
                        tutorial_stage = tutorial_stage + 1;
                        PICKUPGUN();
                    }
                    break;
                case 4:
                    if (globalvars.tutorialgunshoot)
                    {
                        enddoor.SetActive(true);
                        tutorial_stage = tutorial_stage + 1;
                        messagetxt.text = $"Now you can go and exit the tutorial by interacting with the exit using the interact button aka {System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[4])}";
                    }else
                    {
                        messagetxt.text = $"You can shoot by using {System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[5])}";
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
