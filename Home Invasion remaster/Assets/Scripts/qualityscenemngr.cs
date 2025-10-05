using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class qualityscenemngr : MonoBehaviour
{
    void Start()
    {
        if (PlayerPrefs.GetInt("qualitytype",1) == 2)
        {
            foreach (GameObject item in GameObject.FindGameObjectsWithTag("highquality"))
            {
                item.SetActive(false);
            }
        }
    }
}
