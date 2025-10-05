using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class uicontrollerbrowse : MonoBehaviour
{
    public static bool waittillareleased = false;

    private int selectedbtn;

    public bool highlight_def = false;

    public Button[] mainmenubtns;

    private Color originalColor;

    private Color hoverColor;

    private float delay = 0.3f;

    private int buttonpressedstate = 0;
    private int button_A_pressedstate = 0;

    public bool ingame = false;

    public static bool disabled = false;

    public int arraymaxlenghtifnotverif;

    private void Start()
    {
        if (!piracyutils.isrunningoncd())
        {
            Button[] copiedButtons = new Button[arraymaxlenghtifnotverif];

            for (int i = 0; i < arraymaxlenghtifnotverif && i < mainmenubtns.Length; i++)
            {
                copiedButtons[i] = mainmenubtns[i];
            }

            mainmenubtns = copiedButtons;
        }
        originalColor = mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color;
        hoverColor = new Color(originalColor.r, originalColor.g, originalColor.b, 1);
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            Cursor.visible = false;
            if (highlight_def) { mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor; }
        }
    }

    private void LateUpdate()
    {
        if (!ingame)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                Cursor.visible = false;
            }
            else
            {
                Cursor.visible = true;
            }
        }
    }

    private void Update()
    { 
        if (!XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected) { return; }
        if (globalvars.waituntilnobuttonspressed) 
        {
            if (!controllerutils.controlleranykeypressed())
            {
                globalvars.waituntilnobuttonspressed = false;
            }else
            {
                return;
            }
        }
        if (delay > 0)
        {
            delay = delay - Time.deltaTime;
        }
        if (!ingame)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                Cursor.visible = false;
            }
            else
            {
                Cursor.visible = true;
            }
        }
        if (disabled) { return; }
        if (!ingame && delay > 0)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed && buttonpressedstate == 0)
            {
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = originalColor;
                Mathf.Clamp(selectedbtn - 1, 0, mainmenubtns.Length);
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
                buttonpressedstate = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed && buttonpressedstate == 0)
            {
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = originalColor;
                Mathf.Clamp(selectedbtn + 1, 0, mainmenubtns.Length);
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
                buttonpressedstate = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Released && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Released)
            {
                buttonpressedstate = 0;
            }
        }
        else
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed && buttonpressedstate == 0)
            {
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = originalColor;
                Mathf.Clamp(selectedbtn - 1, 0, mainmenubtns.Length);
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
                buttonpressedstate = 1;
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
                buttonpressedstate = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed && buttonpressedstate == 0)
            {
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = originalColor;
                Mathf.Clamp(selectedbtn + 1, 0, mainmenubtns.Length);
                mainmenubtns[selectedbtn].GetComponentInChildren<Text>().color = hoverColor;
                buttonpressedstate = 1;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Released && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Released)
            {
                buttonpressedstate = 0;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && button_A_pressedstate == 0)
            {
                button_A_pressedstate = 1;
                mainmenubtns[selectedbtn].onClick.Invoke();
            }
            else if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
                button_A_pressedstate = 0;
            }
        }
    }

    private void OnDisable()
    {
        if (!ingame)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                Cursor.visible = false;
            }
        }
    }
}
