using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class settings_controller : MonoBehaviour
{
    public GameObject[] uielems;
    public Scrollbar scrollbar;

    private bool itemsdis;

    public GameObject[] stufftodis;
    public GameObject[] stufftoenable;

    private float delay;

    public bool hardcorded = false;

    private int selbtn, btnstate_a, btnstate_dpad;
    private Color hovercolor, originalcolor;

    private void Start()
    {
        selbtn = 0;
        hovercolor = new Color(255f/255f,192f/255f,0,1);
        originalcolor = new Color(255f/255f,192f/255f,0,0.5f);
    }

    private void FixedUpdate()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (!uicontrollerbrowse.disabled)
            {
                uicontrollerbrowse.disabled = true;
            }
            if (itemsdis) { return; }
            foreach (var item in stufftodis)
            {
                item.SetActive(false);
            }
            foreach (var item in stufftoenable)
            {
                item.SetActive(true);
            }
            itemsdis = true;
        }else
        {
            if (!itemsdis) { return; }
            foreach (var item in stufftodis)
            {
                item.SetActive(true);
            }
            foreach (var item in stufftoenable)
            {
                item.SetActive(false);
            }
            itemsdis = false;
        }
    }

    private void Update()
    {
        if (uicontrollerbrowse.waittillareleased) 
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
                uicontrollerbrowse.waittillareleased = false;
            }else
            {
                return;
            }
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed && btnstate_dpad == 0) 
            {
                if (uielems[selbtn].GetComponent<Button>() != null)
                {
                    uielems[selbtn].GetComponentInChildren<Text>().color = originalcolor;
                }else if (uielems[selbtn].GetComponent<Toggle>() != null)
                {
                    uielems[selbtn].GetComponentInChildren<Text>().color = new Color(202f/255f, 182f/255f, 51f/255f, 137f/255f);
                }
                Mathf.Clamp(selbtn - 1, 0, uielems.Length);
                if (uielems[selbtn].GetComponent<Button>() != null)
                {
                    uielems[selbtn].GetComponentInChildren<Text>().color = hovercolor;
                }
                else if (uielems[selbtn].GetComponent<Toggle>() != null)
                {
                    uielems[selbtn].GetComponentInChildren<Text>().color = new Color(202f / 255f, 182f / 255f, 51f / 255f, 1);
                }
                if (hardcorded)
                {
                    if (selbtn <= 5)
                    {
                        scrollbar.value = 1;
                    }else
                    {
                        scrollbar.value = 0.9f;
                    }
                }
                
                btnstate_dpad = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed && btnstate_dpad == 0)
            {
               if (uielems[selbtn].GetComponent<Button>() != null)
               {
                   uielems[selbtn].GetComponentInChildren<Text>().color = originalcolor;
               }
               else if (uielems[selbtn].GetComponent<Toggle>() != null)
               {
                   uielems[selbtn].GetComponentInChildren<Text>().color = new Color(202f / 255f, 182f / 255f, 51f / 255f, 137f / 255f);
               }
               Mathf.Clamp(selbtn + 1, 0, uielems.Length);
               if (uielems[selbtn].GetComponent<Button>() != null)
               {
                   uielems[selbtn].GetComponentInChildren<Text>().color = hovercolor;
               }
               else if (uielems[selbtn].GetComponent<Toggle>() != null)
               {
                   uielems[selbtn].GetComponentInChildren<Text>().color = new Color(202f / 255f, 182f / 255f, 51f / 255f, 1);
               }
               if (hardcorded)
               {
                   if (selbtn <= 5)
                   {
                       scrollbar.value = 1;
                   }
                   else
                   {
                       scrollbar.value = 0.9f;
                   }
               }
                
                btnstate_dpad = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Left == ButtonState.Pressed)
            {
                if (delay <= 0)
                {
                    if (uielems[selbtn].GetComponent<Slider>() != null)
                    {
                        if (uielems[selbtn].GetComponent<Slider>().value - 1 >= uielems[selbtn].GetComponent<Slider>().minValue)
                        {
                            uielems[selbtn].GetComponent<Slider>().value = uielems[selbtn].GetComponent<Slider>().value - 1;
                        }
                    }
                    delay = .1f;
                }
                else
                {
                    delay = delay - Time.deltaTime;
                }
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Right == ButtonState.Pressed)
            {
                if (delay <= 0)
                {
                    if (uielems[selbtn].GetComponent<Slider>() != null)
                    {
                        if (uielems[selbtn].GetComponent<Slider>().value + 1 <= uielems[selbtn].GetComponent<Slider>().maxValue)
                        {
                            uielems[selbtn].GetComponent<Slider>().value = uielems[selbtn].GetComponent<Slider>().value + 1;
                        }
                    }
                    delay = .1f;
                }
                else
                {
                    delay = delay - Time.deltaTime;
                }
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && btnstate_a == 0)
            {
                if (uielems[selbtn].GetComponent<Button>() != null)
                {
                    uielems[selbtn].GetComponent<Button>().onClick.Invoke();
                }
                else if (uielems[selbtn].GetComponent<Toggle>() != null)
                {
                    switch (uielems[selbtn].GetComponent<Toggle>().isOn)
                    {
                        case false:
                            uielems[selbtn].GetComponent<Toggle>().isOn = true;
                            uielems[selbtn].GetComponent<Toggle>().onValueChanged.Invoke(true);
                            break;
                        case true:
                            uielems[selbtn].GetComponent<Toggle>().isOn = false;
                            uielems[selbtn].GetComponent<Toggle>().onValueChanged.Invoke(false);
                            break;
                    }
                }
                btnstate_a = 1;
            }
            if (controllerutils.dpadisreleased())
            {
                btnstate_dpad = 0;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
                btnstate_a = 0;
            }
        }
    }
}
