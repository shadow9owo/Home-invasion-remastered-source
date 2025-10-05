using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class statsupdater : MonoBehaviour
{
    private Text staminacounter,healthcounter;

    public AudioSource heartbeat;
    public RawImage bloodoverlay;

    private float timer1;

    private bool disabled = false;

    private void Start()
    {
        if (PlayerPrefs.GetInt("heart_sfx", 0) == 1)
        {
            heartbeat.volume = 0;
            disabled = true;
        }
    }

    private void Update()
    {
        if (timer1 < 0.2f)
        {
            timer1 = timer1 + Time.deltaTime;
        }else
        {
            if (disabled)
            {
                bloodoverlay.color = new Color(bloodoverlay.color.r, bloodoverlay.color.g, bloodoverlay.color.b, 255 - globalvars.health * 255 / 100);
                timer1 = 0;
            }
            else
            {
                if (globalvars.dead)
                {
                    heartbeat.Stop();
                    return;
                }
                var a = Mathf.Clamp01((100 - globalvars.health) / 100f);
                bloodoverlay.color = new Color(bloodoverlay.color.r, bloodoverlay.color.g, bloodoverlay.color.b,a);
                heartbeat.volume = a;
                timer1 = 0;
            }
        }
    }
    /*
    private string ammostr()
    {
        switch (globalvars.tempeqgun)
        {
            case 1:
                return $"ammo: {globalvars.glockbulletsleft + " \\ " + globalvars.totalammo}";
            case 2:
                return $"ammo: {globalvars.shotgunbulletsleft + " \\ " + globalvars.totalammo}";
            default:
                Debug.Log("OUTPUT NULL");
                return "";
        }
    }*/
}
