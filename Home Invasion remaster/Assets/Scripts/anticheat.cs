using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class anticheat : MonoBehaviour
{
    void Start()
    {
        if (!settingsachivmentloader.badend(1) && !settingsachivmentloader.goodend(1))
        {
            Debug.Log("cheater detected quitting");
            Application.Quit(1);
        }
    }

    public static bool ischeating()
    {
        if (!globalvars.god && !globalvars.issonicc && !globalvars.noreload)
        {
            return false;
        }else
        {
            return true;
        }
    }
}
