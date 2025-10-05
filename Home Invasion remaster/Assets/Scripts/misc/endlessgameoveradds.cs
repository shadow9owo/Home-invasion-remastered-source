using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class endlessgameoveradds : MonoBehaviour
{
    public Text timeplayed;
    void Start()
    {
        int hours = globalvars.endlessmodesectimer / 3600;
        int minutes = (globalvars.endlessmodesectimer % 3600) / 60;
        int seconds = globalvars.endlessmodesectimer % 60;
        timeplayed.text = $"youve survived for\n{hours:00} hours {minutes:00} minutes {seconds:00} seconds";
    }
}
