using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class on_botffa_load : MonoBehaviour
{
    public RawImage loadin;
    private int diff;
    // Start is called before the first frame update
    void Start()
    {
        uicontrollerbrowse.disabled = false;
        diff = globalvars.botdiff;
        globalvars.tutorial_endless_mode_showed = true;
        globalvars.inventory.Add(globalvars.items.AR);
        globalvars.inventory.Add(globalvars.items.Glock);
        globalvars.inventory.Add(globalvars.items.Shotgun);
        globalvars.canmove = true;
        globalvars.cantpause = false;
        globalvars.canshoot = true;
        globalvars.ffascore = 0;
        StartCoroutine(utils.FadeOut(loadin, 2f));
    }
}
