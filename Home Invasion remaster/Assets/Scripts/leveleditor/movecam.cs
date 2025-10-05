using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movecam : MonoBehaviour
{

    private bool isdragging;
    private Vector3 lastmousepos;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            lastmousepos = Input.mousePosition;
            isdragging = true;
        }
        else if (Input.GetMouseButtonUp(1))
        {
            isdragging = false;
        }
        if (isdragging)
        {
            Vector3 currentMousePosition = Input.mousePosition;
            Vector3 mouseDelta = currentMousePosition - lastmousepos;
            transform.Translate(-mouseDelta * Time.deltaTime * 3f * globalvars.sensitivity);

            lastmousepos = currentMousePosition;
        }
    }
}
