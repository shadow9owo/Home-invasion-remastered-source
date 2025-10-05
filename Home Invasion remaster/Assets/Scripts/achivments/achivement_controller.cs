using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;
using UnityEngine.UI;

public class achivement_controller : MonoBehaviour
{
    private Color originalcolor, hovercolor;
    public GameObject[] uielems;
    public Scrollbar slider;
    private int selbtn;
    private int btnstate_dpad, btnstate_a;

    private void Start()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            uicontrollerbrowse.disabled = true;
        }
        slider.value = 1;
        hovercolor = new Color(115f / 255f, 26f / 255f, 38f / 255f, 1f);
        originalcolor = new Color(115f / 255f, 26f / 255f, 38f / 255f, 0.5f);
    }

    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed && btnstate_dpad == 0)
            {
                if (selbtn - 1 != -1)
                {
                    if (uielems[selbtn].GetComponent<Button>() != null)
                    {
                        uielems[selbtn].GetComponentInChildren<Text>().color = originalcolor;
                    }
                    selbtn = selbtn - 1;
                    if (uielems[selbtn].GetComponent<Button>() != null)
                    {
                        uielems[selbtn].GetComponentInChildren<Text>().color = hovercolor;
                    }
                    switch (selbtn)
                    {
                        case 0:
                            slider.value = 1;
                            break;
                        case 1:
                            slider.value = 0;
                            break;
                        default:
                            break;
                    }
                }
                btnstate_dpad = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed && btnstate_dpad == 0)
            {
                if (selbtn + 1 < uielems.Length)
                {
                    if (uielems[selbtn].GetComponent<Button>() != null)
                    {
                        uielems[selbtn].GetComponentInChildren<Text>().color = originalcolor;
                    }
                    selbtn = selbtn + 1;
                    if (uielems[selbtn].GetComponent<Button>() != null)
                    {
                        uielems[selbtn].GetComponentInChildren<Text>().color = hovercolor;
                    }
                    switch (selbtn)
                    {
                        case 0:
                            slider.value = 1;
                            break;
                        case 1:
                            slider.value = 0;
                            break;
                        default:
                            break;
                    }
                }
                btnstate_dpad = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && btnstate_a == 0)
            {
                if (uielems[selbtn].GetComponent<Button>() != null)
                {
                    uielems[selbtn].GetComponent<Button>().onClick.Invoke();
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
