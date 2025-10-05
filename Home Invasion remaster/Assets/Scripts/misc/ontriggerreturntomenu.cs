using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ontriggerreturntomenu : MonoBehaviour
{
    private RawImage transition;
    private float timer1;
    private int seconds;

    private void Start()
    {
        transition = GameObject.FindGameObjectWithTag("exit").GetComponent<RawImage>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        StartCoroutine(triggered());
    }

    private IEnumerator triggered()
    {
        try
        {
            if (!anticheat.ischeating())
            {
                if (PlayerPrefs.GetInt($"time_{SceneManager.GetActiveScene().buildIndex}") < seconds) { PlayerPrefs.SetInt($"time_{SceneManager.GetActiveScene().buildIndex}", seconds); }
                PlayerPrefs.Save();
            }
        }
        catch (System.Exception)
        {

        }
        yield return utils.FadeIn(transition, 0.5f);
        SceneManager.LoadScene(1);
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 12 || SceneManager.GetActiveScene().buildIndex == 13 || SceneManager.GetActiveScene().buildIndex == 14 || SceneManager.GetActiveScene().buildIndex == 15) 
        {
            if (globalvars.dead) return;
            Debug.Log("works");

            timer1 += Time.deltaTime;

            if (timer1 >= 1)
            {
                seconds += 1;
                timer1 = 0;
            }
        }
    }
}
