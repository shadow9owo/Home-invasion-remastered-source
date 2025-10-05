using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class alvolumeupdate : MonoBehaviour
{
    private AudioSource[] audiosourcearr;

    private void Start()
    {
        audiosourcearr = GameObject.FindObjectsOfType<AudioSource>(true);

        foreach (var item in audiosourcearr)
        {
            if (item.volume * globalvars.volume > 1)
            {
                item.volume = 1;
            }else
            {
                item.volume = item.volume * (float)globalvars.volume;
            }
        }
    }
}
