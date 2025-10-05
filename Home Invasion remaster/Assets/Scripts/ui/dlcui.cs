using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class dlcui : MonoBehaviour
{
    public static int dlclvlselected = 0; //0 - first
    public Button left, right, play;
    public RawImage levelssimg,transition;
    public Texture2D[] screenshots;

    public Text difficulty, name , besttime;

    private float timer;

    private void updateinfo()
    {
        switch (dlclvlselected)
        {
            case 0:
                name.text = "CHaos";
                difficulty.text = "DIfficulty - MEDIUM";
                try
                {
                    besttime.text = "BEST TIME: " + utils.converttimetosecandmins(PlayerPrefs.GetInt($"time_{12 + dlclvlselected}")).ToString();
                }
                catch (System.Exception)
                {

                }
                break;
            case 1:
                name.text = "GeNoCiDe";
                difficulty.text = "DIfficulty - LUDACRIOUS";
                try
                {
                    besttime.text = "BEST TIME: " + utils.converttimetosecandmins(PlayerPrefs.GetInt($"time_{12 + dlclvlselected}")).ToString();
                }
                catch (System.Exception)
                {

                }
                break;
            case 2:
                name.text = "EmpTiNeSs";
                difficulty.text = "DIfficulty - EASY";
                try
                {
                    besttime.text = "BEST TIME: " + utils.converttimetosecandmins(PlayerPrefs.GetInt($"time_{12 + dlclvlselected}")).ToString();
                }
                catch (System.Exception)
                {

                }
                break;
            case 3:
                name.text = "aFFteRmAth";
                difficulty.text = "DIfficulty - HARD";
                try
                {
                    besttime.text = "BEST TIME: " + utils.converttimetosecandmins(PlayerPrefs.GetInt($"time_{12 + dlclvlselected}")).ToString();
                }
                catch (System.Exception)
                {

                }
                break;
            default:
                break;
        }
        return;
    }

    private void Start()
    {
        globalvars.waituntilnobuttonspressed = true;
        left.onClick.AddListener(() => StartCoroutine(clickevents(1)));
        right.onClick.AddListener(() => StartCoroutine(clickevents(2)));
        play.onClick.AddListener(() => StartCoroutine(clickevents(3)));
    }

    private void Update()
    {
        timer = timer - Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (globalvars.waituntilnobuttonspressed && !controllerutils.controlleranykeypressed())
        {
            globalvars.waituntilnobuttonspressed = false;
        }
        if (timer < 0)
        {
            timer = 0.1f;
            levelssimg.texture = screenshots[Mathf.Clamp(dlclvlselected,0,screenshots.Length - 1)];
        }
    }

    private void LateUpdate()
    {
        updateinfo();
    }

    private IEnumerator clickevents(int type)
    {
        switch (type)
        {
            case 1:
                dlclvlselected = Mathf.Clamp(dlclvlselected - 1, 0, 2);
                updateinfo();
                break;
            case 2:
                dlclvlselected = Mathf.Clamp(dlclvlselected + 1, 0, 2);
                updateinfo();
                break;
            case 3:
                if (!globalvars.waituntilnobuttonspressed)
                {
                    yield return utils.FadeIn(transition, 0.5f);
                    SceneManager.LoadScene(12 + dlclvlselected);//12 is an offset
                }
                break;
            default:
                break;
        }
    }
}
