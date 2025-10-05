using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class globalvars : MonoBehaviour
{
    public enum leaderboard_types
    {
        bot_ffa_highest_score = 0,
        endless_mode_totalkill
    };

    public enum items
    {
        None,
        Glock, //glock
        Shotgun,
        AR, //ar15
        Katana,
        Doorkey,
        Shoes       
    }

    public static int kills = 0;

    public static bool mp_ui_disabled = false;

    public static string username;

    public static bool noreload = false;

    public static bool issonicc = false;

    public static string mp_tutorial_path = Application.persistentDataPath + "/multiplayer_tutorial.txt";

    public static bool skipmenuanim = false;

    public static double volume = 1;

    public static bool isincutscene = false;

    public static bool trueendisfin = true;

    public static bool stamina_boost = false;
    
    public static int endlessmodesectimer = 0;

    public static bool waituntilnobuttonspressed = false;

    public static bool waittillkeyuppause = false;

    public static bool tutorialgunpickedup = false;
   
    public static bool tutorialgunshoot = false;

    public static bool outdated = false;

    public static string discord_details = "";

    public static string discord_status = "";

    public const int mp_port = 5005;

    public static string mp_lan_ip = "";

    public static bool shopzone = false;

    public static bool ffagameend = false;

    public static int mp_exp = 0;

    public static bool god = false;

    public static bool reloading = false;

    public static int tempeqgun = 0;

    public static bool isgolded = true; //has the dlc

    public static bool develop = false; //developer mode

    public static bool tutorial_endless_mode_showed = false;

    public static int newspaperspickedup = 0; //5 = achivment as thats all of em

    public static bool cantpause = false;

    public static int shotgunbulletsleft = 2;
    public static int glockbulletsleft = 15;
    public static int arbulletsleft = 30;

    public static bool paused = false;

    public static bool botmatchend = false;

    public static int keystats = 0;

    public static bool canmove = true;

    public static bool suicideman = false;

    public static bool dead = false;

    public static float doorinteracttimer = 0.5f;

    public static float uiopennclosetimer = 0.5f;

    public static string preferencesfile = Application.persistentDataPath + "/presence.HIR";

    public static string customlevelpath = Application.persistentDataPath + "/maps/";

    public static string editorcustomlevelpath = Application.persistentDataPath + "/maps/editor/";

    //0 up ; 1 down ; 2 left ; 3 right ; 4 interact ; 5 shoot ; 6 sprint ; 7 switch weapons ; 8 reload ; 9 pause

    public static int mp_enemieskilled = 0;

    public static readonly int[] defkeybinds = { (int)KeyCode.W, (int)KeyCode.S, (int)KeyCode.A, (int)KeyCode.D, (int)KeyCode.E, (int)KeyCode.Mouse0, (int)KeyCode.LeftShift , (int)KeyCode.Q, (int)KeyCode.R, (int)KeyCode.Escape };

    public static int[] keybinds = { (int)KeyCode.W, (int)KeyCode.S, (int)KeyCode.A, (int)KeyCode.D, (int)KeyCode.E, (int)KeyCode.Mouse0, (int)KeyCode.LeftShift, (int)KeyCode.Q, (int)KeyCode.R , (int)KeyCode.Escape };

    public static bool selectingakeybind = false;

    public static bool isinfoshowingendless = false;

    public static bool endless_mode_isinshop = false;

    public static float sensitivity = .1f;

    public static int botdiff = 1;

    public static int ffascore = 0;

    public const string key = "Mc9c9SPKloD7q2Io";

    public static bool isrunning = false;

    public static int totalammo = 30;
    public static int health = 100;
    public static float stamina = 1;
    public static List<items> inventory = new List<items>();
    public static int equipedgun = 0; // 0 none, 1 = glock, 2 = shotgun, 3 = ar , 4 = katana
    public static bool canshoot = false;

    public static int bonusspeed = 0;
    public static int mana = 0; // currency in endless mode
    public static int zombiesleft = 0;
    public static int wave = 1;

    public static bool wasendlesstutorialshowedthisession = false;

    public static bool onstairs = false;

    public static string createdmapname;

    private void Awake()
    {
        preferencesfile = Application.persistentDataPath + "/presence.HIR";
        customlevelpath = Application.persistentDataPath + "/maps/";
        editorcustomlevelpath = Application.persistentDataPath + "/maps/editor/";
        inventory = new List<items>();
    }

    public static void debug()
    {
        newspaperspickedup = 5;
        inventory.Add(items.Doorkey);
        mana = 10000;
        return;
    }

    public static void resetvars()
    {
        kills = 0;
        mp_ui_disabled = false;
        createdmapname = "";
        isincutscene = false;
        stamina_boost = false;
        endlessmodesectimer = 0;
        tempeqgun = 0;
        mp_enemieskilled = 0;
        ffagameend = false;
        botmatchend = false;
        glockbulletsleft = 15;
        arbulletsleft = 30;
        endless_mode_isinshop = false;
        tutorial_endless_mode_showed = false;
        mp_lan_ip = ""; //unused cus skill issue aka i am too bad to add lan
        bonusspeed = 0;
        mana = 0;
        zombiesleft = 0;
        wave = 1;
        totalammo = 30;
        shopzone = false;
        selectingakeybind = false;
        dead = false;
        reloading = false;
        inventory.Clear();
        canmove = true;
        canshoot = false;
        onstairs = false;
        health = 100;
        stamina = 1;
        suicideman = false;
        keystats = 0;
        paused = false;
        shotgunbulletsleft = 2;
        newspaperspickedup = 0;
        equipedgun = 0;
        return;
    }
}
