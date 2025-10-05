using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XInputDotNetPure;

public class mainmenu : MonoBehaviour
{
	public Button endlessmode,closesettingsui,settingsbtn,playbtn,quitbtn,upgradesbtn, quitupgradesui, multiplayerbtn,leveleditor, leveleditorexit,dlcbtn, dlcuiexit;

	public GameObject Multiplayerui, upgradeui, playwarn, settingsui,leveleditorui, dlcui;

	public Text buildint, notificationtxt;

	public RawImage transition;

	private bool transitioning = false;

	private void Start()
	{
		uicontrollerbrowse.disabled = false;
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
		globalvars.resetvars();
		globalvars.isinfoshowingendless = false;
		if (File.Exists(globalvars.preferencesfile))
		{
			string[] pref = File.ReadAllLines(globalvars.preferencesfile);

			for (int i = 0; i < pref.Length; i++)
			{
				byte[] bytes = System.Convert.FromBase64String(pref[i]);
				pref[i] = System.Text.Encoding.UTF8.GetString(bytes);
			}

			if (pref.Length == globalvars.keybinds.Length)
			{
				for (int i = 0; i < pref.Length; i++)
				{
					string base64 = System.Convert.ToBase64String(System.BitConverter.GetBytes(globalvars.keybinds[i]));

					pref[i] = base64;
				}
			}
			else
			{
				File.Delete(globalvars.preferencesfile);
				Debug.LogWarning("Number of lines in preferences file does not match the length of keybinds array.");
			}
		}
		else
		{
			Debug.LogWarning("Preferences file does not exist.");
		}
		if (globalvars.develop)
        {
			buildint.text = "v " + Application.version + " [development build]";
		}else
        {
			if (globalvars.outdated && !globalvars.isgolded)
            {
				buildint.text = "v " + Application.version + " [outdated]";
			}
			else
            {
				buildint.text = "v " + Application.version;
			}
		}
		multiplayerbtn.onClick.AddListener(() => clickevent(9));
		closesettingsui.onClick.AddListener(() => clickevent(7));
		settingsbtn.onClick.AddListener(() => clickevent(6));
		quitupgradesui.onClick.AddListener(() => clickevent(1));
		upgradesbtn.onClick.AddListener(() => clickevent(2));
		quitbtn.onClick.AddListener(() => clickevent(3));
		playbtn.onClick.AddListener(() => clickevent(5));
		endlessmode.onClick.AddListener(() => clickevent(8));
		leveleditor.onClick.AddListener(() => clickevent(10));
		leveleditorexit.onClick.AddListener(() => clickevent(11));
		if ((piracyutils.isrunningoncd() || globalvars.develop) && globalvars.isgolded)
        {
			dlcbtn.gameObject.SetActive(true);
			dlcbtn.onClick.AddListener(() => clickevent(12));
			dlcuiexit.onClick.AddListener(() => clickevent(13));
        }else
        {
			dlcbtn.gameObject.SetActive(false);
		}
	}

	private IEnumerator itransition(int type)
    {
		if (transitioning) yield break;
		transitioning = true;
        switch (type)
        {
			case 1:
				yield return utils.FadeIn(transition, 0.5f);
				globalvars.resetvars();
				if (PlayerPrefs.HasKey("playwarn"))
				{
					if (globalvars.trueendisfin) //set this to true when the true end scene is finished
					{
						if (settingsachivmentloader.badend(1) && settingsachivmentloader.goodend(1) && !settingsachivmentloader.trueend(1))
						{
							SceneManager.LoadScene(9);//true ending
						}
						else
						{
							SceneManager.LoadScene(2);//story
						}
					}
					else
					{
						SceneManager.LoadScene(2);//story
					}
				}
				else
				{
					PlayerPrefs.SetString("playwarn", "");
					SceneManager.LoadScene(8);//tutorial
				}
				break;
			case 2:
				if (PlayerPrefs.GetInt("totalwins", 0) > 0)
				{
					yield return utils.FadeIn(transition, 0.5f);
					SceneManager.LoadScene(5);
				}
				else
				{
					if (!globalvars.isinfoshowingendless)
					{
						StartCoroutine(utils.fadeinandout(notificationtxt.gameObject, 2f, 1));
						globalvars.isinfoshowingendless = true;
					}
				}
				break;
			case 4:
				yield return utils.FadeIn(transition, 0.5f);
				Application.Quit(0);
				break;
			default:
                break;
        }
    }

	private void clickevent(int type) 
	{
        switch (type)
        {
			case 1:
				upgradeui.SetActive(false);
				break;
			case 2:
				if (!upgradeui.activeSelf)
				{
					settingsui.SetActive(false);
					upgradeui.SetActive(true);
					leveleditorui.SetActive(false);
				}
				break;
			case 3:
				StartCoroutine(itransition(4));
				break;
			case 4:
				Debug.Log("removed in remaster (cannot be accessed like this)");
				break;
			case 5:
				StartCoroutine(itransition(1));
				break;
			case 6:
				if (!settingsui.activeSelf)
                {
					if (XInputDotNetPure.GamePad.GetState(XInputDotNetPure.PlayerIndex.One).IsConnected)
                    {
						uicontrollerbrowse.waittillareleased = true;
					}
					upgradeui.SetActive(false);
					settingsui.SetActive(true);
					leveleditorui.SetActive(false);
				}
				break;
			case 7:
				uicontrollerbrowse.disabled = false;
				settingsui.SetActive(false);
				break;
			case 8:
				StartCoroutine(itransition(2));
				break;
			case 9:
				if (PlayerPrefs.GetInt("totalwins", 0) > 0)
				{
					Multiplayerui.SetActive(true);
				}
				else
				{
					if (!globalvars.isinfoshowingendless)
					{
						globalvars.isinfoshowingendless = true;
						StartCoroutine(utils.fadeinandout(notificationtxt.gameObject, 2f, 1));
					}
				}
				break;
			case 10:
				if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
                {
					StartCoroutine(utils.send_notification("the level editor dosent have controller support.", notificationtxt));
                }else
                {
					leveleditorui.SetActive(true);
					upgradeui.SetActive(false);
					settingsui.SetActive(false);
					uicontrollerbrowse.disabled = true;
				}
				break;
			case 11:
				leveleditorui.SetActive(false);
				upgradeui.SetActive(false);
				settingsui.SetActive(false);
				uicontrollerbrowse.disabled = false;
				break;
			case 12: //dlc
				globalvars.waituntilnobuttonspressed = true;
				dlcui.SetActive(!dlcui.activeSelf);
				uicontrollerbrowse.disabled = true;
				break;
			case 13:
				dlcui.SetActive(false);
				uicontrollerbrowse.disabled = false;
				break;
			default:
                break;
        }
    }

	private void Update()
	{
		if (Input.GetKeyDown((KeyCode)globalvars.keybinds[9]))
        {
			if (upgradeui.activeSelf)
            {
				upgradeui.SetActive(false);
            }
			if (settingsui.activeSelf)
            {
				settingsui.SetActive(false);
            }
			if (Multiplayerui.activeSelf)
            {
				Multiplayerui.SetActive(false);
            }
			if (leveleditorui.activeSelf)
            {
				leveleditorui.SetActive(false);
            }
			if (dlcui.activeSelf)
            {
				dlcui.SetActive(false);
            }
		}
	}
}
