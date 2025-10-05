using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using XInputDotNetPure;
using UnityEngine.UI;

public class trueendingcutscene : MonoBehaviour
{
    private bool isfadingout = false;

    public camerashake shake;
    public Text messagetxt;
    private bool triggered = false;
    public GameObject[] nodearr;
    public GameObject player, gun;
    public AudioSource shootsfx, ambience,scaryendgamemusic;
    public RawImage transition,transitionoverlay;
    public Text pressanykeytoreturntomainmenu;

    private bool canreturn = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;

        if (SceneManager.GetActiveScene().buildIndex == 9)
        {
            if (!settingsachivmentloader.trueend(1))
            {
                settingsachivmentloader.trueend(2);
            }
        }
        globalvars.cantpause = true;
        globalvars.canmove = false;
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        gameObject.transform.GetChild(0).gameObject.SetActive(true);
        globalvars.isincutscene = true;
        StartCoroutine(scriptedcutscene());
    }

    private IEnumerator scriptedcutscene()
    {
        Vector2 targetPosition = nodearr[0].transform.position;
        while (Vector2.Distance(player.transform.position, targetPosition) > 0.01f)
        {
            player.transform.position = Vector2.MoveTowards(player.transform.position, targetPosition, 0.02f);
            yield return new WaitForSeconds(0.003f);
        }
        yield return message();
        targetPosition = nodearr[1].transform.position;
        while (Vector2.Distance(player.transform.position, targetPosition) > 0.01f)
        {
            player.transform.position = Vector2.MoveTowards(player.transform.position, targetPosition, 0.01f);
            yield return new WaitForSeconds(0.004f);
        }
        yield return suicide();
    }

    private IEnumerator message()
    {
        messagetxt.text = "NO NO NO";
        yield return utils.FadeInText(messagetxt, 1f);
        yield return utils.FadeOutText(messagetxt, 1f);
        yield return new WaitForSeconds(1f);
        messagetxt.text = "Theres no exit!";
        yield return utils.FadeInText(messagetxt, 1f);
        yield return utils.FadeOutText(messagetxt, 1f);
        yield return new WaitForSeconds(1f);
        messagetxt.text = "I AM STUCK HERE FOREVER.";
        yield return utils.FadeInText(messagetxt, 1f);
        yield return utils.FadeOutText(messagetxt, 1f);
        yield return new WaitForSeconds(1f);
        messagetxt.color = new Color(0.25f, 0, 0);
        messagetxt.text = "Theres no point in existing anymore.";
        yield return utils.FadeInText(messagetxt, 1f);
        yield return utils.FadeOutText(messagetxt,1f);
    }

    private IEnumerator suicide()
    {
        gun.SetActive(true);
        while (Quaternion.Angle(gun.transform.rotation, Quaternion.Euler(gun.transform.rotation.eulerAngles.x, gun.transform.rotation.eulerAngles.y, 132)) > 0.01f)
        {
            gun.transform.rotation = Quaternion.RotateTowards(gun.transform.rotation, Quaternion.Euler(gun.transform.rotation.eulerAngles.x, gun.transform.rotation.eulerAngles.y, 132), 2);
            yield return shake.Shake(0.05f, 0.08f);
            yield return null;
        }
        transition.color = new Color(0, 0, 0, 1);
        GameObject g = Instantiate(shootsfx.gameObject);
        g.SetActive(true);
        ambience.volume = 0;
        scaryendgamemusic.Play();
        yield return new WaitForSeconds(2f);
        transitionoverlay.gameObject.SetActive(true);
        pressanykeytoreturntomainmenu.gameObject.SetActive(true);
        yield return utils.FadeOut(transitionoverlay, 2f);
        yield return new WaitForSeconds(1f);
        canreturn = true;
    }

    private IEnumerator gotomenu()
    {
        isfadingout = true;
        yield return utils.FadeIn(transitionoverlay, 0.8f);
        globalvars.resetvars();
        globalvars.cantpause = false;
        SceneManager.LoadScene(1);
        isfadingout = false;
    }

    private void Update()
    {
        if (canreturn)
        {
            if (controllerutils.controlleranykeypressed() || Input.anyKey)
            {
                if (isfadingout) { return; }
                StartCoroutine(gotomenu());
            }
        }
    }
}
