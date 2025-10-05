using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class endlessstats : MonoBehaviour
{
    public Text mana;
    public Text zombiesleft;
    public Text ffascore;

    private void FixedUpdate()
    {
        try
        {
            mana.text = "mana: " + globalvars.mana;
        }
        catch (System.Exception)
        {

        }
        try
        {
            zombiesleft.text = "zombies left: " + globalvars.zombiesleft;
        }
        catch (System.Exception)
        {

        }
        try
        {
            ffascore.text = "score: " + globalvars.ffascore;
        }
        catch (System.Exception)
        {

        }
    }
}
