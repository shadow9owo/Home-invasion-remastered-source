using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class shopui : MonoBehaviour
{
    private Color originalColor;

    private Color hoverColor;

    private int selectedbtn = 0;

    private int btnstateup = 0;
    private int btnstatedown = 0;

    private int btnstate_A = 0;

    public GameObject cursor;
    public Button closeshop, buyshotgun, buyar, buyammo,speedboost;
    public AudioSource purchase;

    public ScrollRect scrollView;
    public RectTransform[] rects;
    public Button[] rects_btns;

    public GameObject ui;

    private float scrollbarval()
    {
        switch (selectedbtn)
        {
            case 0:
                return 1;
            case 1:
                return 0.8f;
            case 2:
                return 0.6f;
            case 3:
                return 0f;
            case 4:
                return 0f;
            default:
                break;
        }
        return 0;
    }

    private void Start()
    {
        originalColor = new Color(0, 0, 0, 192 / 255f);
        hoverColor = new Color(originalColor.r, originalColor.g, originalColor.b, 1);

        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            rects_btns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
            scrollView.GetComponentInChildren<Scrollbar>().value = scrollbarval();
        }

        globalvars.endless_mode_isinshop = true;
        if (closeshop != null)
        {
            closeshop.onClick.AddListener(() => eventbtn(1));
        }
        if (buyammo != null)
        {
            buyammo.onClick.AddListener(() => eventbtn(2));
        }
        if (buyar != null)
        {
            buyar.onClick.AddListener(() => eventbtn(3));
        }
        if (buyshotgun != null)
        {
            buyshotgun.onClick.AddListener(() => eventbtn(4));
        }
        if (speedboost != null)
        {
            speedboost.onClick.AddListener(() => eventbtn(5));
        }
    }


    private void eventbtn(int e) {
        switch (e)
        {
            case 1:
                globalvars.canmove = true;
                globalvars.cantpause = false;
                cursor.SetActive(true);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                globalvars.endless_mode_isinshop = false;

                ui.SetActive(false);
                break;
            case 2:
                if (globalvars.mana >= 50)
                {
                    globalvars.mana = globalvars.mana - 50;
                    globalvars.totalammo = globalvars.totalammo + 30;
                    purchase.Play();
                }
                break;
            case 3:
                if (globalvars.mana >= 1500 && buyar.GetComponentInChildren<Text>().text != "purchased")
                {
                    globalvars.mana = globalvars.mana - 1500;
                    globalvars.inventory.Add(globalvars.items.AR);
                    purchase.Play();
                    buyar.GetComponentInChildren<Text>().text = "purchased";
                }
                break;
            case 4:
                if (globalvars.mana >= 750 && buyshotgun.GetComponentInChildren<Text>().text != "purchased")
                {
                    globalvars.mana = globalvars.mana - 750;
                    globalvars.inventory.Add(globalvars.items.Shotgun);
                    purchase.Play();
                    buyshotgun.GetComponentInChildren<Text>().text = "purchased";
                }
                break;
            case 5:
                if (globalvars.mana >= 150 && speedboost.GetComponentInChildren<Text>().text != "purchased")
                {
                    globalvars.mana = globalvars.mana - 150;
                    globalvars.bonusspeed = 3;
                    purchase.Play();
                    speedboost.GetComponentInChildren<Text>().text = "purchased";
                }
                break;
            default:
                break;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown((KeyCode)globalvars.keybinds[9]) || XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
        {
            globalvars.canmove = true;
            globalvars.waittillkeyuppause = true;
            cursor.SetActive(true);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            globalvars.endless_mode_isinshop = false;

            ui.SetActive(false);
        }

        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed && btnstateup == 0)
            {
                if (selectedbtn - 1 < 0)
                {
                    selectedbtn = 0;
                }else
                {
                    rects_btns[selectedbtn].GetComponentInChildren<Text>().color = originalColor;
                    selectedbtn = selectedbtn - 1;
                    rects_btns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
                    scrollView.GetComponentInChildren<Scrollbar>().value = scrollbarval();
                }
                btnstateup = 1;
            }
            else if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Released)
            {
                btnstateup = 0;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed && btnstatedown == 0)
            {
                if (selectedbtn + 1 < rects_btns.Length)
                {
                    rects_btns[selectedbtn].GetComponentInChildren<Text>().color = originalColor;
                    selectedbtn = selectedbtn + 1;
                    rects_btns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
                    scrollView.GetComponentInChildren<Scrollbar>().value = scrollbarval();
                }
                btnstatedown = 1;
            }
            else if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Released)
            {
                btnstatedown = 0;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && btnstate_A == 0)
            {
                btnstate_A = 1;
                rects_btns[selectedbtn].onClick.Invoke();
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
                btnstate_A = 0;
            }
        }
    }
}
