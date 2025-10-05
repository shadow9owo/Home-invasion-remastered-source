using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class loadeffectnew : MonoBehaviour
{
    public RawImage transition;
    public Text warning;

    private void Awake()
    {
        Time.timeScale = 1;
        if (!transition.gameObject.activeSelf)
        {
            transition.gameObject.SetActive(true);
        }
        if (!globalvars.isgolded)
        {
            warning.gameObject.SetActive(false);
        }else
        {
            if (globalvars.develop)
            {
                warning.gameObject.SetActive(false);
            }else
            {
                if (!piracyutils.isrunningoncd())
                {
                    warning.gameObject.SetActive(true);
                }
                else
                {
                    warning.gameObject.SetActive(false);
                }
            }
        }
    }

    private void Start()
    {
        StartCoroutine(transit());
    }

    private IEnumerator transit()
    {
        yield return new WaitForSeconds(.5f);
        yield return utils.FadeOut(transition, 1f);
        yield return new WaitForSeconds(2);
        yield return utils.FadeIn(transition, 1f);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(1);
    }
}
