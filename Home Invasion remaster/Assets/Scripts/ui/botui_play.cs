using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class botui_play : MonoBehaviour
{
    public Slider slider;
    public Button play;

    private void Start()
    {
        play.onClick.AddListener(() => clickevents(1));
    }

    private void clickevents(int e)
    {
        switch (e)
        {
            case 1:
                globalvars.botdiff = (int)slider.value;
                SceneManager.LoadScene(7);
                break;
            default:
                break;
        }
    }
}
