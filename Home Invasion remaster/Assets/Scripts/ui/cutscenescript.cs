using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class cutscenescript : MonoBehaviour
{
    private VideoPlayer vp;
    public GameObject credits;
    private bool nextinputskip = false;
    public Text skiptxt;
    private float timer1;

    private bool creditsshowing = false;

    private void Start()
    {
        vp = GetComponent<VideoPlayer>();
    }

    private void Update()
    {
        timer1 = timer1 + Time.deltaTime;

        if (Input.anyKeyDown) {
            if (creditsshowing) { SceneManager.LoadScene(1); }
            if (nextinputskip)
            {
                SceneManager.LoadScene(1);
            }
            skiptxt.gameObject.SetActive(true);
            nextinputskip = true;
            StartCoroutine(utils.send_notification("Press any key again to skip this cutscene and the credits.", skiptxt));
        }
    }

    private void FixedUpdate()
    {
        if (timer1 > vp.length)
        {
            creditsshowing = true;
            skiptxt.gameObject.SetActive(false);
            credits.SetActive(true);
        }
    }
}
