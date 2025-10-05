using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class keybindmanager : MonoBehaviour
{
    public GameObject ui;
    public int type = 0;  //0 up ; 1 down ; 2 left ; 3 right ; 4 interact ; 5 shoot ; 6 sprint ; 7 switch weapons ; 8 reload ; 9 pause
    private Text keybindbuttontext;
    private Button keybindbutton;
    public Button savekeybinds;
    public Button resetkeybinds;

    private float ctime = 0;

    private void Start()
    {
        if (resetkeybinds != null)
        {
            resetkeybinds.onClick.AddListener(() => resetkeybindsv());
        }
        keybindbutton = GetComponent<Button>();
        keybindbuttontext = GetComponentInChildren<Text>();

        keybindbuttontext.text = Enum.GetName(typeof(KeyCode), globalvars.keybinds[type]);

        keybindbutton.onClick.AddListener(() => selectkeybind());
        if (savekeybinds != null)
        {
            savekeybinds.onClick.AddListener(() => savekeybindsclicked());
        }
    }
    private void Update()
    {
        ctime = ctime + Time.deltaTime;
        if (ctime > 0.2)
        {
            keybindbuttontext.text = Enum.GetName(typeof(KeyCode), globalvars.keybinds[type]);
            ctime = 0;
        }
        if (!globalvars.selectingakeybind && Input.GetKeyDown(KeyCode.Escape) && ui != null)
        {
            ui.SetActive(false);
        }
    }
    void resetkeybindsv()
    {
        globalvars.keybinds = globalvars.defkeybinds;
        keybindbuttontext.text = Enum.GetName(typeof(KeyCode), globalvars.keybinds[type]);
        savekeybindsclicked();

    }
    void selectkeybind()
    {
        if (globalvars.selectingakeybind)
        {
            return;
        }
        globalvars.selectingakeybind = true;
        keybindbuttontext.text = "select a keybind (esc to cancel)";
        StartCoroutine(keybinder());
    }

    void savekeybindsclicked()
    {
        savefilemanager.savepreferences();
    }

    IEnumerator keybinder()
    {
        bool a = true;
        while (a)
        {
            foreach (KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(keyCode))
                {
                    keybindbuttontext.text = keyCode.ToString();
                    globalvars.keybinds[type] = (int)keyCode;
                    globalvars.selectingakeybind = false;
                    a = false;
                    yield break;
                }
            }

            yield return null;
        }
    }
}
