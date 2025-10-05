using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dlcitemgiver : MonoBehaviour
{
    public int type;
    private float timer = 1;
    private bool ran = false;

    private void Update()
    {
        if (timer < 0 && !ran)
        {
            ran = true;
            switch (type)
            {
                case 1:
                    globalvars.bonusspeed = 3;
                    globalvars.inventory.Add(globalvars.items.Shotgun);
                    globalvars.totalammo = 150;
                    break;
                case 2:
                    globalvars.bonusspeed = 1;
                    globalvars.inventory.Add(globalvars.items.AR);
                    globalvars.totalammo = 120;
                    break;
                case 3:
                    globalvars.inventory.Add(globalvars.items.Glock);
                    globalvars.totalammo = 60;
                    break;
                case 4:
                    globalvars.inventory.Add(globalvars.items.AR);
                    globalvars.totalammo = 90;
                    globalvars.bonusspeed = 1;
                    break;
                default:
                    break;
            }
        }
        else if (!ran && timer > 0)
        {
            timer = timer - Time.deltaTime;
        }
    }
}
