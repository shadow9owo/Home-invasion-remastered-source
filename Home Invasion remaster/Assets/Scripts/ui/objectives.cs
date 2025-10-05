using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class objectives : MonoBehaviour
{
    private float timer1;

    public Text objectivestext;

    private bool disable = false;

    private void Start()
    {
        updateobjectives();
    }

    private void Update()
    {
        if (!disable)
        {
            if (timer1 < 0.5f)
            {
                timer1 = timer1 + Time.deltaTime;
            }
            else
            {
                timer1 = 0;
                updateobjectives();
            }
        }
    }

    public void updateobjectives()
    {
        if (SceneManager.GetActiveScene().buildIndex != 5)
        {
            if (SceneManager.GetActiveScene().buildIndex == 9)
            {
                objectivestext.text = "there are no objectives.";
                disable = true;
            }else
            {
                switch (globalvars.keystats)
                {
                    case 0:
                        objectivestext.text = "no objectives found yet.\n(hint : interact with the door)";
                        break;
                    case 1:
                        objectivestext.text = "find the key.\n(hint : explore)";
                        break;
                    case 2:
                        objectivestext.text = "return to the door\nand use the key.";
                        break;
                }
            }
        }else
        {
            objectivestext.text = "there are no objectives in endless mode.";
            disable = true;
        }
        return;
    }
}
