using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class delafterxsec : MonoBehaviour
{
    public int sec;
    private float timepassed;

    void Update()
    {
        if (timepassed > sec)
        {
            Destroy(this.gameObject);
        }else
        {
            timepassed = timepassed + Time.deltaTime;
        }     
    }
}
