using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;
using UnityEngine.SceneManagement;

public class ontriggerchangescene : MonoBehaviour
{
    private bool transitioned = false;
    private int pressed = 0;
    private bool near = false;
    public Text message;
    public RawImage transitiong;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            near = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            near = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            near = false;
        }
    }

    private void Update()
    {    
        if (transitioned) { return; }
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && pressed == 0)
            {
                StartCoroutine(transition());
            }
        }else
        {
            if (Input.GetKeyDown((KeyCode)globalvars.keybinds[4]))
            {
                StartCoroutine(transition());
            }
        }
    }

    private IEnumerator transition()
    {
        transitioned = true;
        globalvars.canmove = false;
        yield return utils.FadeIn(transitiong, 2);
        yield return new WaitForSeconds(0.1f);
        pressed = 1;
        globalvars.tutorialgunpickedup = false;
        globalvars.tutorialgunshoot = false;
        globalvars.resetvars();
        SceneManager.LoadScene(2);
    }
}
