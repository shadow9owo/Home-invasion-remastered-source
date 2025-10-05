using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class brightness_boost : MonoBehaviour
{
    public SpriteRenderer sr;

    private void Start()
    {
        //brightness_boost
        if (PlayerPrefs.GetInt("brightness_boost",1) == 1)
        {
            sr.color = new Color(1, 1, 1, .7f);
        }
        else
        {
            sr.color = new Color(1, 1, 1, 0.9843f);
        }
    }
}
