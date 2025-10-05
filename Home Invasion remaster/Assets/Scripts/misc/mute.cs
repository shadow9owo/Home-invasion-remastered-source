using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Discord;
using System.Net;
using System.IO;

public class mute : MonoBehaviour
{
	private long discord_app_id = 1232431008306167829;
	private string largeimage = "logo";
	private string largetext = "Home Invasion Remastered";

	private float timer1;

	private long timeplayedfor = 0;

	private bool canruncallbacks = true;

	private long time;

	public Discord.Discord discord;

	private string[] buffer = new string[4];

	public GameObject dontdestroy;

	public AudioSource ad;

	private AudioSource music;


    private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(dontdestroy);
		QualitySettings.vSyncCount = PlayerPrefs.GetInt("vsync", 1);

		Application.targetFrameRate = 200; // hard cap

	    if (!PlayerPrefs.HasKey("fullscreen"))
        {
			PlayerPrefs.SetInt("fullscreen", 1);
		}
		if (PlayerPrefs.GetInt("fullscreen", 1) == 1)
		{
			Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
		}else if (PlayerPrefs.GetInt("fullscreen", 1) == 0)
        {
			Screen.SetResolution(1280, 720, false);
		}
		if (SceneManager.GetActiveScene().buildIndex == 0)
		{
			//music.Pause();
		}
		if (PlayerPrefs.GetInt("muted") == 1 && SceneManager.GetActiveScene().buildIndex != 0)
        {

		}
		else if (PlayerPrefs.GetInt("muted") == 0 && SceneManager.GetActiveScene().buildIndex != 0)
		{

		}
		if (PlayerPrefs.GetFloat("volume",-1) == -1)
        {
			PlayerPrefs.SetFloat("volume", 1);
			globalvars.volume = 1;
        }else
        {
			globalvars.volume = PlayerPrefs.GetFloat("volume", -1);
		}
	}

    private void Start()
    {
		if (!Directory.Exists(globalvars.customlevelpath))
        {
			Directory.CreateDirectory(globalvars.customlevelpath);
        }
		if (!Directory.Exists(globalvars.editorcustomlevelpath))
		{
			Directory.CreateDirectory(globalvars.editorcustomlevelpath);
		}

		if (!File.Exists(Application.persistentDataPath + "/leveleditorguide.txt"))
        {
			File.WriteAllLines(Application.persistentDataPath + "/leveleditorguide.txt", globaldata.editortutorial);
        }

		if (!File.Exists(Application.persistentDataPath + "/profilenotez.txt"))
		{
			File.WriteAllLines(Application.persistentDataPath + "/profilenotez.txt", globaldata.note);
		}

		string temptimeplayedforvar = "";

		try
        {
			temptimeplayedforvar = Encryption.DecryptString(PlayerPrefs.GetString("totaltime", ""), globalvars.key);
		}
        catch (Exception)
        {
			temptimeplayedforvar = "";
        }
		if (temptimeplayedforvar == "")
        {
			timeplayedfor = 0;
        }
		else
        {
			System.Int64.TryParse(temptimeplayedforvar, out timeplayedfor);
        }

        try
        {
			using (WebClient client = new WebClient())
			{
				string result = client.DownloadString("https://raw.githubusercontent.com/shadow9owo/Versions/main/hir.txt");
				if (!result.Contains(Application.version))
				{
					if (Application.version.ToLower().Contains("alpha")) 
					{
						globalvars.outdated = false;
					}
					else
                    {
						globalvars.outdated = true;
					}
				}
			}
		}
        catch
        {
			globalvars.outdated = false;
        }
		discord = new Discord.Discord(discord_app_id, (System.UInt64)Discord.CreateFlags.NoRequireDiscord);
		time = System.DateTimeOffset.Now.ToUnixTimeMilliseconds();
	}

    private void LateUpdate()
    {
		UpdateDiscordStatus();
    }

    private void Update()
	{
		if (timer1 >= 60)
        {
			timeplayedfor = timeplayedfor + 1;
			string temptimeplayedforvar = Encryption.EncryptString(timeplayedfor.ToString(), globalvars.key);
			PlayerPrefs.SetString("totaltime", temptimeplayedforvar);
			timer1 = 0;
		}
		else
        {
			timer1 = timer1 + Time.deltaTime;
        }

        try
        {
			discord.RunCallbacks();
        }
        catch 
        {
			canruncallbacks = false;
        }

		if (Input.anyKeyDown)
		{
			for (int i = 0; i < buffer.Length - 1; i++)
			{
				buffer[i] = buffer[i + 1];
			}
			buffer[buffer.Length - 1] = Input.inputString;

			string concatenatedString = string.Concat(buffer);

			if (concatenatedString.ToLower().Contains("god"))
			{
				buffer = new string[4];
				if (true)
				{
					if (globalvars.god)
					{
						globalvars.god = false;
					}
					else
					{
						globalvars.god = true;
					}
				}
				else
				{
					if (SceneManager.GetActiveScene().buildIndex != 0)
					{
						ad.Play();
					}
				}
			}
			else if (concatenatedString.ToLower().Contains("fast"))
			{
				buffer = new string[4];
				if (true)
				{
					if (globalvars.issonicc)
					{
						globalvars.issonicc = false;
					}
					else
					{
						globalvars.issonicc = true;
					}
				}
				else
				{
					if (SceneManager.GetActiveScene().buildIndex != 0)
					{
						ad.Play();
					}
				}
			}
			else if (concatenatedString.ToLower().Contains("ammo"))
			{
				buffer = new string[4];
				if (true)
				{
					if (globalvars.noreload)
					{
						globalvars.noreload = false;
					}
					else
					{
						globalvars.noreload = true;
					}
				}
				else
				{
					if (SceneManager.GetActiveScene().buildIndex != 0)
					{
						ad.Play();
					}
				}
			}
		}
	}

	string discord_string(int e)
	{
		if (e == 1)
		{
			if (globalvars.discord_details == "")
			{
				return "Playing Home Invasion Remastered";
			}
			else
			{
				return globalvars.discord_details;
			}
		}
		else if (e == 2)
        {
			if (globalvars.discord_status == "")
			{
				switch (SceneManager.GetActiveScene().buildIndex)
				{
					case 0:
						return "On loading screen";
					case 1:
						return "In menu";
					case 2:
						return "Playing Story mode";
					case 3:
						return "Watching the good ending cutscene";
					case 4:
						return "Watching the bad ending cutscene";
					case 5:
						return "Playing Endless mode";
					case 6:
						return "Playing FFA on LAN";
					case 7:
						return "Playing FFA with bots";
					case 8:
						return "Playing the Tutorial";
					case 9:
						return "Playing - .... . / . -. -.. .. -. --.";
					case 10:
						if (string.IsNullOrEmpty(globalvars.createdmapname))
                        {
							return $"Creating an custom map";
						}
						else
                        {
							return $"Creating {globalvars.createdmapname}";
						}
					case 11:
						if (string.IsNullOrEmpty(globalvars.createdmapname))
						{
							return $"Playing an custom map";
						}
						else
						{
							return $"Playing {globalvars.createdmapname}";
						}
					case 12 | 13 | 14 | 15:
						return "Playing an map from the GOLDEN EDITION";
					default:
						break;
				}
			}
			else
			{
				return globalvars.discord_status;
			}
		}
		else
        {
			return "";
        }
		return "";
	}

	void UpdateDiscordStatus()
    {
		if (!canruncallbacks) return;

		try
		{
			var activitymanager = discord.GetActivityManager();
			var activity = new Discord.Activity
			{
				Details = discord_string(1),
				State = discord_string(2),
				Assets =
				{
					LargeImage = largeimage,
					LargeText = largetext
				},
				Timestamps =
				{
					Start = time
				}
			};

			activitymanager.UpdateActivity(activity, (res) => 
			{ 
				if (res != Discord.Result.Ok)
                {
					Debug.Log($"{DateTime.UtcNow}: " + res);
                }
			});
        }
        catch 
        {
			canruncallbacks = false;
        }
    }

    private void OnApplicationQuit()
    {
		discord.Dispose();
	}
}
