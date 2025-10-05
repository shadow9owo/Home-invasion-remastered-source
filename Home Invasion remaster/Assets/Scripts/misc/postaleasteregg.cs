using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class postaleasteregg : MonoBehaviour
{
    private bool interacted = false;
    private bool interactmsgshowed = false;
    public Text message;
    private bool near;
    public RawImage rw;
    public AudioSource postalsfx;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            near = false;
        }
    }

    void Update()
    {
        if (!interacted)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                if (near && !interactmsgshowed)
                {
                    interactmsgshowed = true;
                    StartCoroutine(utils.send_notification("Press A to inspect.", message));
                }
                if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                {
                    StartCoroutine(postaleff());
                    interacted = true;
                }
            }
            else
            {
                if (near && !interactmsgshowed)
                {
                    interactmsgshowed = true;
                    StartCoroutine(utils.send_notification("Press E to inspect.", message));
                }
                if (near && Input.GetKeyDown(KeyCode.E))
                {
                    StartCoroutine(postaleff());
                    interacted = true;
                }
            }
        }
    }

    private IEnumerator postaleff()
    {
        rw.gameObject.SetActive(true);
        decimal progress = 0m;
        while (rw.color.a != 0.04f)
        {
            progress = progress + 0.001m;
            yield return new WaitForSeconds(0.01f);
            rw.color = new Color(rw.color.r, rw.color.g, rw.color.b, (float)progress);
        }
        postalsfx.Play();
        yield return new WaitForSeconds(1);
        while (rw.color.a != 0)
        {
            progress = progress - 0.001m;
            yield return new WaitForSeconds(0.01f);
            rw.color = new Color(rw.color.r, rw.color.g, rw.color.b, (float)progress);
        }
        rw.gameObject.SetActive(false);
        yield return utils.send_notification("Its a copy of postal 1.", message);
    }
}
