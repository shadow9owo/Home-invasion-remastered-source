using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class tableseasteregg : MonoBehaviour
{
    private GameObject stufftoenable;
    private void Start()
    {
        stufftoenable = this.gameObject;
        Random.InitState((int)Time.time);
        if (Random.Range(1,50) == 25)
        {
            stufftoenable.GetComponent<RawImage>().enabled = true;
        }
    }
}
