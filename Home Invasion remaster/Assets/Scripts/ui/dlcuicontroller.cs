using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class dlcuicontroller : MonoBehaviour
{
    public GameObject ui;
    public GameObject[] elements;
    private int dpadstate = 0, btnstate = 0,selectedelem = 0;

    private Color originalcolor, hovercolor;

    private void Start()
    {
        originalcolor = elements[selectedelem].GetComponentInChildren<Text>().color;
        hovercolor = new Color(elements[selectedelem].GetComponentInChildren<Text>().color.r, elements[selectedelem].GetComponentInChildren<Text>().color.g, elements[selectedelem].GetComponentInChildren<Text>().color.b,1);
        elements[selectedelem].GetComponentInChildren<Text>().color = new Color(elements[selectedelem].GetComponentInChildren<Text>().color.r, elements[selectedelem].GetComponentInChildren<Text>().color.g, elements[selectedelem].GetComponentInChildren<Text>().color.b, 1);
    }

    private void FixedUpdate()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
        {
            uicontrollerbrowse.disabled = false;
            ui.SetActive(false);
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Left == ButtonState.Pressed && dpadstate == 0)
        {
            dpadstate = 1;
            dlcui.dlclvlselected = Mathf.Clamp(dlcui.dlclvlselected - 1, 0, 2);
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Right == ButtonState.Pressed && dpadstate == 0)
        {
            dpadstate = 1;
            dlcui.dlclvlselected = Mathf.Clamp(dlcui.dlclvlselected + 1, 0, 2);
        }
        if (controllerutils.dpadisreleased())
        {
            dpadstate = 0;
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && btnstate == 0)
        {
            btnstate = 1;
            elements[selectedelem].GetComponent<Button>().onClick.Invoke();
        }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
        {
            btnstate = 0;
        }
    }
}
