using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class settingsmanager : MonoBehaviour
{
    public Button quality_low, quality_high;
    public InputField hexcolor;
    public Text applymsg,volumetxt,sensititytxt;
    public Slider volumeslider,settingslider;

    public RawImage hexcolorpreview;

    public Toggle vsync,fullscreen,brightness_boost,disable_heart_sfx;

    void Start()
    {
        globalvars.sensitivity = PlayerPrefs.GetFloat("sens",1) / 10;
        hexcolorpreview.color = utils.HexToRGBVector3(PlayerPrefs.GetString("cursorcolor", "#FFFFFF"));
        hexcolor.onEndEdit.AddListener(OnEndEdit);
        if (PlayerPrefs.GetInt("qualitytype") == 2)
        {
            objectenum(false);
        }
        if (PlayerPrefs.GetInt("brightness_boost", 1) == 1)
        {
            brightness_boost.isOn = true;
        }
        else
        {
            brightness_boost.isOn = false;
        }
        if (PlayerPrefs.GetInt("vsync",1) == 1)
        {
            vsync.isOn = true;
            QualitySettings.vSyncCount = 1;
        }else
        {
            vsync.isOn = false;
            QualitySettings.vSyncCount = 0;
        }
        if (PlayerPrefs.GetInt("fullscreen",0) == 1)
        {
            fullscreen.isOn = true;
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
        }
        else
        {
            fullscreen.isOn = false;
            Screen.SetResolution(1280, 720, false);
        }
        if (PlayerPrefs.GetInt("heart_sfx", 0) == 1)
        {
            disable_heart_sfx.isOn = true;
        }
        else
        {
            disable_heart_sfx.isOn = false;
        }
        if (globalvars.volume != 1)
        {
            volumetxt.text = $"{globalvars.volume * 100}% volume";
        }
        else
        {
            volumetxt.text = $"{volumeslider.value * 10}% volume";
        }

        vsync.onValueChanged.AddListener(delegate { onqualitychanged(3); });
        fullscreen.onValueChanged.AddListener(delegate { onqualitychanged(4); });
        quality_high.onClick.AddListener(() => onqualitychanged(1));
        quality_low.onClick.AddListener(() => onqualitychanged(2));
        brightness_boost.onValueChanged.AddListener(delegate { onqualitychanged(5); });
        disable_heart_sfx.onValueChanged.AddListener(delegate { onqualitychanged(6); });
        volumeslider.onValueChanged.AddListener(delegate { onqualitychanged(7); });
        settingslider.onValueChanged.AddListener(delegate { onqualitychanged(8); });

        volumeslider.value = (float)globalvars.volume * 10;
        string sout = (settingslider.value / 10f).ToString("N2");
        sensititytxt.text = $"{sout} sensitivity";
        settingslider.value = globalvars.sensitivity * 100;
        Debug.Log(globalvars.sensitivity * 100);
    }

    private void OnEndEdit(string value)
    {
        if (utils.isvalidhex(value))
        {
            applymsg.text = "applied successfully";
            PlayerPrefs.SetString("cursorcolor", value);
            StartCoroutine(utils.fadeinandout(applymsg.gameObject, 1));
            hexcolorpreview.color = utils.HexToRGBVector3(value);
        }
        else
        {
            if (utils.isvalidhex("#" + value))
            {
                applymsg.text = "applied successfully";
                PlayerPrefs.SetString("cursorcolor", value);
                StartCoroutine(utils.fadeinandout(applymsg.gameObject, 1));
                hexcolorpreview.color = utils.HexToRGBVector3(value);
            }
            else
            {
                applymsg.text = "failed to apply";
                StartCoroutine(utils.fadeinandout(applymsg.gameObject, 1));
            }
        }
    }
      
    private void onqualitychanged(int type)
    {
        switch (type)
        {
            case 1:
                PlayerPrefs.SetInt("qualitytype",type);
                objectenum(true);
                break;
            case 2:
                PlayerPrefs.SetInt("qualitytype", type);
                objectenum(false);
                break;
            case 3:
                if (vsync.isOn)
                {
                    PlayerPrefs.SetInt("vsync", 1);
                    QualitySettings.vSyncCount = 1;
                }
                else
                {
                    PlayerPrefs.SetInt("vsync", 0);
                    QualitySettings.vSyncCount = 0;
                }
                break;
            case 4:
                if (fullscreen.isOn)
                {
                    Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
                    PlayerPrefs.SetInt("fullscreen",1);
                }else
                {
                    Screen.SetResolution(1280, 720,false);
                    PlayerPrefs.SetInt("fullscreen",0);
                }
                break;
            case 5:
                if (brightness_boost.isOn)
                {
                    PlayerPrefs.SetInt("brightness_boost", 1);
                }
                else
                {
                    PlayerPrefs.SetInt("brightness_boost", 0);
                }
                break;
            case 6:
                if (brightness_boost.isOn)
                {
                    PlayerPrefs.SetInt("heart_sfx", 1);
                }
                else
                {
                    PlayerPrefs.SetInt("heart_sfx", 0);
                }
                break;
            case 7:
                volumetxt.text = $"{volumeslider.value * 10}% volume";
                PlayerPrefs.SetFloat("volume", volumeslider.value / 10);
                globalvars.volume = volumeslider.value / 10;
                break;
            case 8:
                string sout = (settingslider.value / 10f).ToString("N2");
                sensititytxt.text = $"{sout} sensitivity";
                globalvars.sensitivity = settingslider.value /10;
                PlayerPrefs.SetFloat("sens", globalvars.sensitivity);
                Debug.Log(globalvars.sensitivity);
                break;
            default:
                break;
        }
    }

    private void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) { this.gameObject.SetActive(false); uicontrollerbrowse.disabled = false; }
        }
    }

    public static void objectenum(bool enable)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.CompareTag("highquality"))
            {
                obj.SetActive(enable);
            }
        }
    }
}
