using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mainmenufadein : MonoBehaviour
{
    private RawImage ri;

    private void Start()
    {
        StartCoroutine(fadeout());
    }

    private IEnumerator fadeout()
    {
        ri = GetComponent<RawImage>();
        ri.color = new Color(ri.color.r, ri.color.g, ri.color.b, 255);
        yield return utils.FadeOut(ri, 2f);
        ri.color = new Color(ri.color.r, ri.color.g, ri.color.b, 0);
    }
}
