using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class endlesstimer : MonoBehaviour
{
    private float timer1;

    private void Start()
    {
        globalvars.endlessmodesectimer = 0;
    }

    private void Update()
    {
        if (globalvars.dead) return;

        timer1 += Time.deltaTime;

        if (timer1 >= 1)
        {
            globalvars.endlessmodesectimer += 1;
            timer1 = 0;
        }
    }
}
