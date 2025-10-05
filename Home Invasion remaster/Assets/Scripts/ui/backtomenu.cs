using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class backtomenu : MonoBehaviour
{
    private Button btn;
    // Start is called before the first frame update
    void Start()
    {
        btn = this.GetComponent<Button>();
        btn.onClick.AddListener(() => clicked());
    }

    void clicked()
    {
        globalvars.tutorialgunpickedup = false;
        globalvars.tutorialgunshoot = false;
        globalvars.paused = false;
        Time.timeScale = 1f;
        globalvars.health = 100;
        globalvars.stamina = 1;
        globalvars.inventory.Clear();
        globalvars.equipedgun = 0;
        globalvars.suicideman = false;
        globalvars.newspaperspickedup = 0;
        globalvars.resetvars();
        AudioListener.pause = false;
        SceneManager.LoadScene(1);
    }
}
