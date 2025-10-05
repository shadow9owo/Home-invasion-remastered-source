using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class onendlessload : MonoBehaviour
{
    public RawImage loadin;
    public GameObject newspapertutorialgui;
    public AudioSource paper;

    private void Awake()
    {
        globalvars.resetvars();
    }

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(tutorial());
    }
    IEnumerator tutorial()
    {
        globalvars.canmove = false;
        globalvars.cantpause = true;
        yield return StartCoroutine(utils.FadeOut(loadin, 2f));
        newspapertutorialgui.SetActive(true);
        if (globalvars.wasendlesstutorialshowedthisession)
        {

        }else
        {
            paper.PlayOneShot(paper.clip);
        }
    }
}
