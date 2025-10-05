using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ingamebars : MonoBehaviour
{
    public Slider healthbar, staminabar;

    private Color defhealthbarcolr, defstaminabarcolr;

    private bool invhealthbar, invstaminabar;

    private void Start()
    {
        defhealthbarcolr = healthbar.gameObject.GetComponentInChildren<Image>().color;
        defstaminabarcolr = staminabar.gameObject.GetComponentInChildren<Image>().color;
        defhealthbarcolr = new Color(255/255, 0, 0, 1);
        defstaminabarcolr = new Color(0, 66/255, 255/255, 1);
    }

    private void FixedUpdate()
    {
        if (globalvars.health <= 5f)
        {
            invhealthbar = true;
            foreach (var item in healthbar.gameObject.GetComponentsInChildren<Image>())
            {
                item.color = new Color(0, 0, 0, 0);
            }
        }
        else
        {
            if (invhealthbar)
            {
                invhealthbar = false;
                foreach (var item in healthbar.gameObject.GetComponentsInChildren<Image>())
                {
                    item.color = defhealthbarcolr;
                }
            }
            healthbar.value = globalvars.health;
        }

        if (globalvars.stamina <= 0.1f)
        {
            invstaminabar = true;
            foreach (var item in staminabar.gameObject.GetComponentsInChildren<Image>())
            {
                item.color = new Color(0, 0, 0, 0);
            }
        }
        else
        {
            if (invstaminabar)
            {
                invstaminabar = false;
                foreach (var item in staminabar.gameObject.GetComponentsInChildren<Image>())
                {
                    item.color = defstaminabarcolr;
                }
            }
            staminabar.value = globalvars.stamina;
        }
    }
}
