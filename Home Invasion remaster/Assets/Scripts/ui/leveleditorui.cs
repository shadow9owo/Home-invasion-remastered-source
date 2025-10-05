using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.IO;

public class leveleditorui : MonoBehaviour
{
    public Button createlvlbtn,playalvl,openmapdir,opentutorialbtn;
    public InputField inputfieldnameeditor,inputfieldloadlvl;

    private void Start()
    {
        createlvlbtn.onClick.AddListener(() => clickevents(1));
        playalvl.onClick.AddListener(() => clickevents(2));
        openmapdir.onClick.AddListener(() => clickevents(3));
        opentutorialbtn.onClick.AddListener(() => clickevents(4));
    }

    private void clickevents(int type)
    {
        switch (type)
        {
            case 1:
                if (inputfieldnameeditor.text.Length < 1 || inputfieldnameeditor.text.Length > 17)
                {
                    return;
                }
                globalvars.resetvars();
                globalvars.createdmapname = inputfieldnameeditor.text;
                SceneManager.LoadScene(10);
                break;
            case 2:
                if (inputfieldloadlvl.text.Length < 1 || inputfieldloadlvl.text.Length > 17)
                {
                    return;
                }
                if (!File.Exists(globalvars.customlevelpath + inputfieldloadlvl.text + ".json")) return;
                globalvars.resetvars();
                globalvars.createdmapname = inputfieldloadlvl.text;
                SceneManager.LoadScene(11);
                break;
            case 3:
                Process.Start(globalvars.customlevelpath);
                break;
            case 4:
                Process.Start(Application.persistentDataPath + "/leveleditorguide.txt");
                break;
            default:
                break;
        }
    }
}
