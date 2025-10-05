using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class timeeastereggs : MonoBehaviour
{
    public GameObject birthday, winter;

    int month, day;

    private void Start()
    {
        month = System.DateTime.Now.Month;
        day = System.DateTime.Now.Day;

        if (day == 27 && month == 2)
        {
            birthday.SetActive(true);
        }else if (month == 12)
        {
            winter.SetActive(true);
        }
    }
}
