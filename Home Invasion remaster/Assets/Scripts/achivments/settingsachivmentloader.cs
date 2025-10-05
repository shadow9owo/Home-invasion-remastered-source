using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;
using System.IO;

public class settingsachivmentloader : MonoBehaviour
{

    public Button confirm_btn;

    public Button yes, no;
    public GameObject confirmui;

    public Text confirmtxt;

    private bool confirmed = false;

    public RawImage logoelembadend;
    public RawImage logoelemgoodend;
    public RawImage logoelem1979;
    public RawImage logoelemreadallaboutit;
    public RawImage logoelemsuicideman;
    public RawImage logoendlessbeat;
    public RawImage logobestrank;
    public RawImage trueendingrank;

    public Text acnamebadend;
    public Text acnamegoodend;
    public Text acname1979;
    public Text acnamereadallaboutit;
    public Text acnamesuicideman;
    public Text acnameendlessbeat;
    public Text acnamebestrankbeat;
    public Text acnametrueendingbeat;

    public Texture2D bestranklogo;
    public Texture2D _1979logo;
    public Texture2D badendlogo;
    public Texture2D goodendlogo;
    public Texture2D readallaboutitlogo;
    public Texture2D suicidemanlogo;
    public Texture2D endlessbeatlogo;
    public Texture2D trueendingbeatlogo;

    public Texture2D locked;

    private void FixedUpdate()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            confirmtxt.gameObject.SetActive(true);
        }else
        {
            confirmtxt.gameObject.SetActive(false);
        }
    }

    private void deletestatsandachivments()
    {
        PlayerPrefs.DeleteKey("totalkills");
        PlayerPrefs.DeleteKey("totalwins");
        PlayerPrefs.DeleteKey("suicideman");
        PlayerPrefs.DeleteKey("readallaboutit");
        PlayerPrefs.DeleteKey("badend");
        PlayerPrefs.DeleteKey("goodend");
        PlayerPrefs.DeleteKey("1979");
        PlayerPrefs.DeleteKey("endlessbeat");
        PlayerPrefs.DeleteKey("bestrank");
        PlayerPrefs.DeleteKey("trueend");

        statloader.reload();
        Reload();
        return;
    }

    private void Start()
    {
        uicontrollerbrowse.disabled = false;
        confirm_btn.onClick.AddListener(() => Event(3));
        yes.onClick.AddListener(() => Event(2));
        no.onClick.AddListener(() => Event(1));
        Reload();
    }

    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
           if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) { uicontrollerbrowse.disabled = false; this.gameObject.SetActive(false); }
        }
    }

    private void Event(int type)
    {
        switch (type)
        {
            case 1:
                uicontrollerbrowse.disabled = false;
                confirmui.SetActive(false);
                break;
            case 2:
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    PlayerPrefs.DeleteAll();
                    DirectoryInfo di = new DirectoryInfo(Application.persistentDataPath);
                    try
                    {
                        foreach (FileInfo a in di.EnumerateFiles("*.*", SearchOption.AllDirectories))
                        {
                            a.Delete();
                        }
                    }
                    catch (System.Exception ex)
                    {
                        Debug.LogError(ex.Message);
                    }
                    Application.Quit(0);
                }
                else
                {
                    deletestatsandachivments();
                    confirmui.SetActive(false);
                }
                break;
            case 3:
                if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
                {
                    if (confirmed)
                    {
                        deletestatsandachivments();
                    }else
                    {
                        confirmed = true;
                    }
                }
                else
                {
                    confirmui.SetActive(true);
                }
                break;
            default:
                break;
        }
    }

    private void OnDisable()
    {
        confirmed = false;
    }

    //types 1 = read aka isunlocked ; 2 = unlock 
    public static bool suicideman(int type)
    {
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("suicideman");
            case 2:
                PlayerPrefs.SetInt("suicideman", 1);
                return true;
        }
        return true;
    }

    public static bool trueend(int type)
    {
        Debug.Log("called");
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("trueend");
            case 2:
                PlayerPrefs.SetInt("trueend", 1);
                return true;
        }
        return true;
    }

    public static bool bestrank(int type)
    {
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("bestrank");
            case 2:
                PlayerPrefs.SetInt("bestrank", 1);
                return true;
        }
        return true;
    }

    public static bool endlessbeat(int type)
    {
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("endlessbeat");
            case 2:
                PlayerPrefs.SetInt("endlessbeat", 1);
                return true;
        }
        return true;
    }
    public static bool readallaboutit(int type)
    {
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("readallaboutit");
            case 2:
                PlayerPrefs.SetInt("readallaboutit", 1);
                return true;
        }
        return true;
    }
    public static bool badend(int type)
    {
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("badend");
            case 2:
                PlayerPrefs.SetInt("badend", 1);
                return true;
        }
        return true;
    }
    public static bool goodend(int type)
    {
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("goodend");
            case 2:
                PlayerPrefs.SetInt("goodend", 1);
                return true;
        }
        return true;
    }
    public static bool _1979(int type)
    {
        switch (type)
        {
            case 1:
                return PlayerPrefs.HasKey("1979");
            case 2:
                PlayerPrefs.SetInt("1979", 1);
                return true;
        }
        return true;
    }

    private void Reload()
    {
        if (suicideman(1) == true)
        {
            logoelemsuicideman.texture = suicidemanlogo;
            acnamesuicideman.text = "suicideman" + " [unlocked]";
            Debug.Log(suicideman(1));
        }
        else
        {
            logoelemsuicideman.texture = locked;
            acnamesuicideman.text = "locked";
            Debug.Log(suicideman(1));
        }
        if (readallaboutit(1) == true)
        {
            logoelemreadallaboutit.texture = readallaboutitlogo;
            acnamereadallaboutit.text = "readallaboutit" + " [unlocked]";
        }
        else
        {
            Debug.Log(readallaboutit(1));
            logoelemreadallaboutit.texture = locked;
            acnamereadallaboutit.text = "locked";
        }
        if (badend(1) == true)
        {
            logoelembadend.texture = badendlogo;
            acnamebadend.text = "badend" + " [unlocked]";
        }
        else
        {
            logoelembadend.texture = locked;
            acnamebadend.text = "locked";
        }
        if (goodend(1) == true)
        {
            logoelemgoodend.texture = goodendlogo;
            acnamegoodend.text = "goodend" + " [unlocked]";
        }
        else
        {
            logoelemgoodend.texture = locked;
            acnamegoodend.text = "locked";
        }
        if (_1979(1) == true)
        {
            logoelem1979.texture = _1979logo;
            acname1979.text = "1979" + " [unlocked]";
        }
        else
        {
            logoelem1979.texture = locked;
            acname1979.text = "locked";
        }
        if (endlessbeat(1) == true)
        {
            logoendlessbeat.texture = endlessbeatlogo;
            acnameendlessbeat.text = "endless mode completed" + " [unlocked]";
        }
        else
        {
            logoendlessbeat.texture = locked;
            acnameendlessbeat.text = "locked";
        }
        if (bestrank(1) == true)
        {
            logobestrank.texture = bestranklogo;
            acnamebestrankbeat.text = "not in copper." + " [unlocked]";
        }
        else
        {
            logobestrank.texture = locked;
            acnamebestrankbeat.text = "locked";
        }
        if (trueend(1) == true)
        {
            trueendingrank.texture = trueendingbeatlogo;
            acnametrueendingbeat.text = "true ending beaten" + " [unlocked]";
        }
        else
        {
            trueendingrank.texture = locked;
            acnametrueendingbeat.text = "locked";
        }
        return;
    }
}
