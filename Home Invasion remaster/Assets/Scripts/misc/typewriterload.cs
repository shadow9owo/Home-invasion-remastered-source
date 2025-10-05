using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class typewriterload : MonoBehaviour
{
    private float delay = 0;
    private int messageprt = 0;
    public string message;
    public Text typewritter, pressanykey;
    private bool pressanykeyvisible = false;
    private void Start()
    {
        StartCoroutine(onload());
        PlayerPrefs.SetInt("loaded", 1);
    }

    private void Update()
    {
        if (pressanykeyvisible)
        {
            if (controllerutils.controlleranykeypressed() || Input.anyKeyDown)
            {
                globalvars.waituntilnobuttonspressed = true;
                SceneManager.LoadScene(1);
            }
        }
        if (messageprt < message.Length)
        {
            if (delay < 0.12f)
            {
                delay = delay + Time.deltaTime;
            }
            else
            {
                typewritter.text = typewritter.text + (char)message[messageprt];
                if (typewritter.text == "fair warning")
                {
                    typewritter.text = typewritter.text + "\n\n -";
                }
                messageprt = messageprt + 1;
                delay = 0;
            }
        }else
        {
            if (delay > 2)
            {
                SceneManager.LoadScene(1);
            }else
            {
                delay = delay + Time.deltaTime;
            }
        }
    }

    private IEnumerator onload()
    {
        yield return new WaitForSeconds(2);
        yield return StartCoroutine(utils.FadeInText(pressanykey, 1));
        pressanykeyvisible = true;
    }
}
