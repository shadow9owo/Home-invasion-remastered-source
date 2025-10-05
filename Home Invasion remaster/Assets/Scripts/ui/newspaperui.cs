using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class newspaperui : MonoBehaviour
{
    private float timer2;
    public GameObject radovanpavlicek;
    public Text text;
    private bool interacted = false;
    private float timer1 = 0;
    public GameObject suicideeventtrigger;
    public GameObject cursor;
    public Text tutorialtext;
    public bool istutorial = false;

    public GameObject[] faces;
    public Text dialoguetxt;
    public GameObject dialogueui;

    private bool manualclose = false;

    private int buttonstate = 0;

    private void Start()
    {
        if (Input.anyKey)
        {
            buttonstate = 1;
        }
        if (istutorial)
        {
            RawImage x = GetComponentInChildren<RawImage>();
            if (!globalvars.wasendlesstutorialshowedthisession)
            {
                x.color = new Color(x.color.r, x.color.g, x.color.b, 1);
                tutorialtext.gameObject.SetActive(true);
            }
            globalvars.canmove = false;
            globalvars.cantpause = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (radovanpavlicek != null)
        {
            if (radovanpavlicek.activeSelf)
            {
                if (timer2 < 0.1f)
                {
                    timer2 = timer2 + Time.deltaTime;
                }
                else
                {
                    radovanpavlicek.SetActive(false);
                }
            }
        }
        if (istutorial)
        {
            if (Input.GetKeyDown(KeyCode.Space) || controllerutils.controlleranykeypressed())
            {
                if (XInputDotNetPure.GamePad.GetState(XInputDotNetPure.PlayerIndex.One).Buttons.Back == XInputDotNetPure.ButtonState.Pressed)
                {
                    globalvars.waittillkeyuppause = true;
                }
                Time.timeScale = 1;
                globalvars.inventory.Add(globalvars.items.Glock);
                this.gameObject.SetActive(false);
                globalvars.canmove = true;
                globalvars.cantpause = false;
                globalvars.wasendlesstutorialshowedthisession = true;
                globalvars.tutorial_endless_mode_showed = true;
            }
            else if (globalvars.wasendlesstutorialshowedthisession)
            {
                Time.timeScale = 1;
                globalvars.inventory.Add(globalvars.items.Glock);
                this.gameObject.SetActive(false);
                globalvars.canmove = true;
                globalvars.cantpause = false;
                globalvars.tutorial_endless_mode_showed = true;
            }
        }else
        {
            if (buttonstate == 1)
            {
                if (!Input.anyKey)
                {
                    buttonstate = 0;
                }
            }
            if (Input.anyKeyDown && !interacted && buttonstate == 0)
            {
                if (controllerutils.controlleranykeypressed())
                {
                    globalvars.waituntilnobuttonspressed = true;
                }
                cursor.SetActive(true);
                interacted = true;
                globalvars.cantpause = false;
                foreach (var item in GetComponentsInChildren<Text>(true))
                {
                    item.gameObject.SetActive(false);
                }
                foreach (var item in GetComponentsInChildren<RawImage>())
                {
                    item.color = new Color(item.color.r, item.color.b, item.color.g, 0);
                }
                if (this.gameObject.name == "newspaper4")
                {
                    manualclose = true;
                    StartCoroutine(showdialogue());
                }
                else if (this.gameObject.name == "newspaper5")
                {
                    suicideeventtrigger.SetActive(true);
                    if (Random.Range(1, 3) == 2)
                    {
                        Debug.Log("scary");
                        if (!settingsachivmentloader._1979(1))
                        {
                            settingsachivmentloader._1979(2);
                            radovanpavlicek.SetActive(true);
                        }
                    }
                }
                if (globalvars.newspaperspickedup >= 5 && !settingsachivmentloader.readallaboutit(1))
                {
                    StartCoroutine(utils.send_notification("achivement unlocked\n[readallaboutit]", text));
                }
                else
                {
                    if (!manualclose)
                    {
                        StartCoroutine(utils.send_notification("+1 newspaper", text));
                    }
                }
            }
            if (!manualclose)
            {
                if (interacted && timer1 < 3)
                {
                    timer1 = timer1 + Time.deltaTime;
                }
                else if (interacted && timer1 > 3)
                {
                    timer1 = 0;
                    StartCoroutine(utils.FadeOutText(text, 0));
                    this.gameObject.SetActive(false);
                }
            }
        }
    }
    private IEnumerator showdialogue()
    {
        string[] arr =
        {
               "....",
               "i was a fool to go and investigate this."
        };

        globalvars.canmove = false;
        globalvars.cantpause = true;
        globalvars.canshoot = false;

        yield return dialoguesystem.dialogue(arr, 0.2f, dialoguetxt, faces, dialogueui);

        this.gameObject.SetActive(false);
    }
}
