using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;
using UnityEngine.UI;

public class mainmenu_mp_ui_controller : MonoBehaviour
{
    private int selbtn,dpad_btn_state,button_a_state,current_tab;

    private float delay = 0.5f;

    private Color hovercolor;
    private Color originalrcolor;

    public Text[] tabtxtlist;
    public GameObject[] bot_elems, stat_elems ,mp_elements;
    
    void Start()
    {
        hovercolor = new Color(0, 0, 0, 1);
        originalrcolor = new Color(0, 0, 0, 0.5f);
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (current_tab == 0)
            {
                bot_elems[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = hovercolor;
            }
            if (controllerutils.dpadispressed())
            {
                dpad_btn_state = 1;
            }
        }
        uicontrollerbrowse.disabled = true;
    }

    private void OnDisable()
    {
        uicontrollerbrowse.disabled = false;
    }

    void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (globalvars.mp_ui_disabled) { return; }
            if (delay > 0) { delay = delay - Time.deltaTime; return; }
            if (controllerutils.dpadisreleased())
            {
                dpad_btn_state = 0;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Left == ButtonState.Pressed && dpad_btn_state == 0)
            {
                    switch (current_tab)
                    {
                        case 0:
                            if (bot_elems[selbtn].GetComponent<Slider>() != null)
                            {
                                if (bot_elems[selbtn].GetComponent<Slider>().value - 1 != bot_elems[selbtn].GetComponent<Slider>().minValue - 1)
                                {
                                    bot_elems[selbtn].GetComponent<Slider>().value = bot_elems[selbtn].GetComponent<Slider>().value - 1;
                                }
                            }
                            else if (bot_elems[selbtn].GetComponent<Button>() != null)
                            {
                                selbtn = 0;
                                tabtxtlist[current_tab].color = originalrcolor;
                                current_tab = Mathf.Clamp(current_tab - 1, 0, tabtxtlist.Length - 1);
                                tabtxtlist[current_tab].color = hovercolor;
                                tabtxtlist[current_tab].GetComponentInParent<Button>().onClick.Invoke();
                                if (bot_elems[selbtn].GetComponent<Button>() != null)
                                {
                                    bot_elems[selbtn].GetComponentInChildren<Text>().color = originalrcolor;
                                }
                                bot_elems[selbtn].GetComponentInChildren<Text>().color = hovercolor;
                            }
                            break;
                        case 1:
                             selbtn = 0;
                             tabtxtlist[current_tab].color = originalrcolor;
                             current_tab = Mathf.Clamp(current_tab - 1, 0, tabtxtlist.Length - 1);
                             tabtxtlist[current_tab].color = hovercolor;
                             tabtxtlist[current_tab].GetComponentInParent<Button>().onClick.Invoke();
                             break;
                        case 2:
                             mp_elements[selbtn].GetComponentInChildren<Text>().color = originalrcolor;
                             selbtn = 0;
                             tabtxtlist[current_tab].color = originalrcolor;
                             current_tab = Mathf.Clamp(current_tab - 1, 0, tabtxtlist.Length - 1);
                             tabtxtlist[current_tab].color = hovercolor;
                             tabtxtlist[current_tab].GetComponentInParent<Button>().onClick.Invoke();
                             break;
                        default:
                             break;
                    }
                
                dpad_btn_state = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Right == ButtonState.Pressed && dpad_btn_state == 0)
            {
                switch (current_tab)
                {
                    case 0:
                        if (bot_elems[selbtn].GetComponent<Slider>() != null)
                        {
                            if (bot_elems[selbtn].GetComponent<Slider>().value + 1 <= bot_elems[selbtn].GetComponent<Slider>().maxValue)
                            {
                                bot_elems[selbtn].GetComponent<Slider>().value = bot_elems[selbtn].GetComponent<Slider>().value + 1;
                            }
                        }
                        else if (bot_elems[selbtn].GetComponent<Button>() != null)
                        {
                            selbtn = 0;
                            tabtxtlist[current_tab].color = originalrcolor;
                            current_tab = Mathf.Clamp(current_tab + 1, 0, tabtxtlist.Length - 1);
                            tabtxtlist[current_tab].color = hovercolor;
                            tabtxtlist[current_tab].GetComponentInParent<Button>().onClick.Invoke();
                            if (bot_elems[selbtn].GetComponent<Button>() != null)
                            {
                                bot_elems[selbtn].GetComponentInChildren<Text>().color = originalrcolor;
                            }
                            bot_elems[selbtn].GetComponentInChildren<Text>().color = hovercolor;
                        }
                        break;
                    case 1:
                        selbtn = 0;
                        tabtxtlist[current_tab].color = originalrcolor;
                        current_tab = Mathf.Clamp(current_tab + 1, 0, tabtxtlist.Length - 1);
                        tabtxtlist[current_tab].color = hovercolor;
                        tabtxtlist[current_tab].GetComponentInParent<Button>().onClick.Invoke();
                        mp_elements[selbtn].GetComponentInChildren<Text>().color = hovercolor;
                        break;
                    case 2:
                        if (mp_elements[selbtn].GetComponent<Button>() != null)
                        {
                            selbtn = 0;
                            tabtxtlist[current_tab].color = originalrcolor;
                            current_tab = Mathf.Clamp(current_tab + 1, 0, tabtxtlist.Length - 1);
                            tabtxtlist[current_tab].color = hovercolor;
                            tabtxtlist[current_tab].GetComponentInParent<Button>().onClick.Invoke();
                            mp_elements[selbtn].GetComponentInChildren<Text>().color = hovercolor;
                        }
                        break;
                    default:
                        break;
                }
                dpad_btn_state = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed && dpad_btn_state == 0)
            {
                switch (current_tab)
                {
                    case 0:
                        if (bot_elems[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (bot_elems[selbtn].GetComponent<Button>() != null)
                        {
                            bot_elems[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = originalrcolor;
                        }
                        selbtn = Mathf.Clamp(selbtn - 1, 0, bot_elems.Length - 1);
                        if (bot_elems[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (bot_elems[selbtn].GetComponent<Button>() != null)
                        {
                            bot_elems[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = hovercolor;
                        }
                        break;
                    case 1:
                        break;
                    case 2:
                        if (mp_elements[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (mp_elements[selbtn].GetComponent<Button>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = originalrcolor;
                        }
                        else if (mp_elements[selbtn].GetComponent<Toggle>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Toggle>().GetComponentInChildren<Text>().color = originalrcolor;
                        }
                        selbtn = Mathf.Clamp(selbtn - 1, 0, mp_elements.Length - 1);
                        if (mp_elements[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (mp_elements[selbtn].GetComponent<Button>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = hovercolor;
                        }
                        else if (mp_elements[selbtn].GetComponent<Toggle>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Toggle>().GetComponentInChildren<Text>().color = hovercolor;
                        }
                        break;
                    default:
                        break;
                }
                dpad_btn_state = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed && dpad_btn_state == 0)
            {
                switch (current_tab)
                {
                    case 0:
                        if (bot_elems[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (bot_elems[selbtn].GetComponent<Button>() != null)
                        {
                            bot_elems[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = originalrcolor;
                        }
                        selbtn = Mathf.Clamp(selbtn + 1, 0, bot_elems.Length - 1);
                        if (bot_elems[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (bot_elems[selbtn].GetComponent<Button>() != null)
                        {
                            bot_elems[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = hovercolor;
                        }
                        break;
                    case 1:
                        break;
                    case 2:
                        Debug.Log(selbtn);

                        if (mp_elements[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (mp_elements[selbtn].GetComponent<Button>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = originalrcolor;
                        }
                        else if (mp_elements[selbtn].GetComponent<Toggle>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Toggle>().GetComponentInChildren<Text>().color = originalrcolor;
                        }
                        selbtn = Mathf.Clamp(selbtn + 1, 0, mp_elements.Length - 1);
                        if (mp_elements[selbtn].GetComponent<Slider>() != null)
                        {

                        }
                        else if (mp_elements[selbtn].GetComponent<Button>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Button>().GetComponentInChildren<Text>().color = hovercolor;
                        }
                        else if (mp_elements[selbtn].GetComponent<Toggle>() != null)
                        {
                            mp_elements[selbtn].GetComponent<Toggle>().GetComponentInChildren<Text>().color = hovercolor;
                        }
                        break;
                    default:
                        break;
                }
                dpad_btn_state = 1;
            }
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && button_a_state == 0)
        {
            switch (current_tab)
            {
                case 0:
                    if (bot_elems[selbtn].GetComponent<Slider>() != null)
                    {

                    }
                    if (bot_elems[selbtn].GetComponent<Button>() != null)
                    {
                        if (!bot_elems[selbtn].activeSelf) return;
                        bot_elems[selbtn].GetComponent<Button>().onClick.Invoke();
                    }
                    break;
                case 1:
                    break;
                case 2:
                    if (mp_elements[selbtn].GetComponent<Slider>() != null)
                    {

                    }
                    if (mp_elements[selbtn].GetComponent<Button>() != null)
                    {
                        if (!mp_elements[selbtn].activeSelf) return;
                        mp_elements[selbtn].GetComponent<Button>().onClick.Invoke();
                    }
                    if (mp_elements[selbtn].GetComponent<Toggle>() != null)
                    {
                        mp_elements[selbtn].GetComponent<Toggle>().isOn = !mp_elements[selbtn].GetComponent<Toggle>().isOn;
                    }
                    break;
                default:
                    break;
            }
            button_a_state = 1;
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
        {
            button_a_state = 0;
        }
    }
}
