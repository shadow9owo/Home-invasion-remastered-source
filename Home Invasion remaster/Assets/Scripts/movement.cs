using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using XInputDotNetPure;
using UnityEngine.Tilemaps;

public class movement : MonoBehaviour
{
    private float timergunswitchtiemr = .2f;

    private int pause_buttonstate = 0;

    private bool rungibgunendless = true;

    public AudioSource reloadsfx1,reloadsfx2,reloadsfx3;

    private SpriteRenderer[] srarr;
    private Tilemap[] tilearr;

    public float zoomFactor = 2f;
    public float zoomSpeed = 5f;
    public GameObject pausemenu;
    public GameObject gameovrscreen;
    public GameObject gun_glock, gun_shotgun, gun_ar, katana;
    public GameObject playerghost;

    public GameObject[] spawnpointarr;

    public Text bulletcount;
    public Text currentequipedweapon;
    public Text godmodeactive;

    public GameObject cursor;

    public SpriteRenderer darkoverlay;

    public GameObject[] uielementstodestroy;

    public Rigidbody2D player;
    public Camera mainCamera;
    private Transform playerTransform;
    private float originalSize;
    private bool zoomedOut;
    public static bool nearenemy;
    private float timer1;
    private float timer2;
    private float timer3;
    private float timer4;
    private float timer5 = 3;
    private float timer6 = 3;

    private float spawnprotection;
    private bool regenerating = false;

    private bool damageanimating;

    private Color originalcolor;

    private float Speed()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.LeftShoulder == ButtonState.Pressed)
            {
                if (globalvars.stamina <= 0)
                {
                    globalvars.isrunning = false;
                    return 3f + globalvars.bonusspeed;
                }
                else
                {
                    if (SceneManager.GetActiveScene().buildIndex == 9)
                    {
                        globalvars.isrunning = false;
                        return 3f + globalvars.bonusspeed;
                    }
                    else
                    {
                        globalvars.isrunning = true;
                        return 5f + globalvars.bonusspeed;
                    }
                }
            }
            else
            {
                globalvars.isrunning = false;
                return 3f + globalvars.bonusspeed;
            }
        }
        else
        {
            if (Input.GetKey((KeyCode)globalvars.keybinds[6]))
            {
                if (globalvars.stamina <= 0)
                {
                    globalvars.isrunning = false;
                    return 3f + globalvars.bonusspeed;
                }else
                {
                    if (SceneManager.GetActiveScene().buildIndex == 9)
                    {
                        globalvars.isrunning = false;
                        return 3f + globalvars.bonusspeed;
                    }
                    else
                    {
                        globalvars.isrunning = true;
                        return 5f + globalvars.bonusspeed;
                    }
                }
            }
            else
            {
                globalvars.isrunning = false;
                return 3f + globalvars.bonusspeed;
            }
        }
    }

    private IEnumerator regenerate()
    {
        regenerating = true;
        while (globalvars.health < 100)
        {
            if (timer5 > 1)
            {
                regenerating = false;
                globalvars.health = Mathf.Min(globalvars.health, 100);
                yield break;
            }
            else
            {
                yield return new WaitForSeconds(0.7f);
                globalvars.health += 5;
            }
        }
        if (globalvars.health > 100)
        {
            globalvars.health = 100;
        }
        regenerating = false;
    }


    private void Start()
    {
        originalcolor = player.gameObject.GetComponent<SpriteRenderer>().color;
        AudioListener.pause = false;
        globalvars.resetvars();
        if (globalvars.develop)
        {
            globalvars.debug();
        }
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            globalvars.totalammo = 90;
        }
        Cursor.visible = false;
        originalSize = mainCamera.orthographicSize;
        player = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        playerTransform = GetComponent<Transform>();
        srarr = GameObject.FindObjectsOfType<SpriteRenderer>();
        tilearr = GameObject.FindObjectsOfType<Tilemap>();
        if (SceneManager.GetActiveScene().buildIndex == 11)
        {
            globalvars.inventory.Add(globalvars.items.Glock);
            globalvars.inventory.Add(globalvars.items.Shotgun);
            globalvars.inventory.Add(globalvars.items.AR);
            globalvars.totalammo = 999;
        }
        Debug.Log(globalvars.bonusspeed);
    }

    private IEnumerator fancyassdeathfadeout()
    {
        Light[] hq = FindObjectsOfType<Light>();

        foreach (var item in hq)
        {
            item.gameObject.SetActive(false);
        }
        foreach (var item in uielementstodestroy)
        {
            item.gameObject.SetActive(false);
        }

        while (darkoverlay.color.a < 1)
        {
            yield return new WaitForSeconds(0.05f);
            if (darkoverlay.color.a + 0.0025f > 1)
            {
                darkoverlay.color = new Color(darkoverlay.color.r, darkoverlay.color.b, darkoverlay.color.g, 1);
            }
            else
            {
                darkoverlay.color = new Color(darkoverlay.color.r, darkoverlay.color.b, darkoverlay.color.g, darkoverlay.color.a + 0.0025f);
            }
        }

        Time.timeScale = 0f;
        yield break;
    }

    private void Die()
    {
        if (SceneManager.GetActiveScene().buildIndex == 7 || SceneManager.GetActiveScene().buildIndex == 6)
        {
            int gameobjectint;
            gameobjectint = Random.Range(0, spawnpointarr.Length);
            player.transform.position = spawnpointarr[gameobjectint].transform.position;
            globalvars.health = 100;
            globalvars.totalammo = 30;
            globalvars.arbulletsleft = 30;
            globalvars.glockbulletsleft = 15;
            globalvars.shotgunbulletsleft = 2;
            globalvars.stamina = 1;
            globalvars.reloading = false;

            reloadsfx1.Stop();
            reloadsfx2.Stop();
            reloadsfx3.Stop();

            if (PlayerPrefs.GetString("mp_totaldeaths", "") == "")
            {
                PlayerPrefs.SetString("mp_totaldeaths", Encryption.EncryptString("1", globalvars.key));
            }else
            {
                int tmpint;
                string tmpstr = Encryption.DecryptString(PlayerPrefs.GetString("mp_totaldeaths"),globalvars.key);
                System.Int32.TryParse(tmpstr, out tmpint);
                tmpint = tmpint + 1;
                tmpstr = Encryption.EncryptString(tmpint.ToString(), globalvars.key);
                PlayerPrefs.SetString("mp_totaldeaths", tmpstr);
            }
        }
        else
        {
            globalvars.canshoot = false;
            globalvars.dead = true;
            Cursor.visible = true;
            cursor.SetActive(false);
            StartCoroutine(fancyassdeathfadeout());
            gun_glock.SetActive(false);
            gameovrscreen.SetActive(true);
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        try
        {
            Debug.Log(col.collider.name);
            if (SceneManager.GetActiveScene().buildIndex == 6 || SceneManager.GetActiveScene().buildIndex == 7)
            {
                if (col.collider.CompareTag("enemy_bullet"))
                {
                    if (globalvars.health - 20 <= 0)
                    {
                        Die();
                    }
                    else
                    {
                        if (!damageanimating)
                        {
                            StartCoroutine(damaged_anim());
                        }
                        globalvars.health = globalvars.health - 20;
                    }
                    Destroy(col.collider.gameObject);
                }
            }
            else
            {
                if (col.collider.tag == "enemy" && !gameovrscreen.activeSelf)
                {
                    if (globalvars.health > 2)
                    {
                        if (!damageanimating)
                        {
                            StartCoroutine(damaged_anim());
                        }
                        timer5 = 3;
                        globalvars.health -= 2;
                        nearenemy = true;
                    }
                }
            }
        
        }
        catch (System.Exception)
        {
            
        }
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        try
        {
            Debug.Log(col.collider.name);
            if (SceneManager.GetActiveScene().buildIndex == 6 || SceneManager.GetActiveScene().buildIndex == 7)
            {
                if (col.collider.CompareTag("enemy_bullet"))
                {
                    Destroy(col.collider.gameObject);
                }
            }
        }
        catch (System.Exception)
        {

        }
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        try
        {
            Debug.Log(col.collider.name);
            if (SceneManager.GetActiveScene().buildIndex == 6 || SceneManager.GetActiveScene().buildIndex == 7)
            {

            }
            else
            {
                if (col.collider.tag == "enemy" && !gameovrscreen.activeSelf)
                {
                    timer5 = 0;
                    nearenemy = false;
                }
            }
        }
        catch (System.Exception)
        {

        }
    }

    private void LateUpdate()
    {
        switch (globalvars.god)
        {
            case true:
                godmodeactive.text = "god mode is active";
                globalvars.health = 100;
                globalvars.stamina = 1;
                break;
            case false:
                godmodeactive.text = "";
                break;
        }
        if (SceneManager.GetActiveScene().buildIndex != 2)
        {
            switch (globalvars.equipedgun)
            {
                case 1:
                    bulletcount.text = "ammo: " + globalvars.glockbulletsleft + " \\ " + globalvars.totalammo;
                    break;
                case 2:
                    bulletcount.text = "ammo: " + globalvars.shotgunbulletsleft + " \\ " + globalvars.totalammo;
                    break;
                case 3:
                    bulletcount.text = "ammo: " + globalvars.arbulletsleft + " \\ " + globalvars.totalammo;
                    break;
                case 4:
                    bulletcount.text = "";
                    break;
                default:
                    bulletcount.text = "";
                    break;
            }
        }
        else
        {
            switch (globalvars.tempeqgun)
            {
                case 1:
                    bulletcount.text = "ammo: " + globalvars.glockbulletsleft + " \\ " + globalvars.totalammo;
                    break;
                case 2:
                    bulletcount.text = "ammo: " + globalvars.shotgunbulletsleft + " \\ " + globalvars.totalammo;
                    break;
                default:
                    break;
            }
        }
        currentequipedweapon.text = System.Enum.GetName(typeof(globalvars.items),globalvars.equipedgun);
        Vector3 b = new Vector3(playerTransform.position.x, playerTransform.position.y, -100f);
        mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, b, 0.125f);

        if (SceneManager.GetActiveScene().buildIndex == 5)
        {
            if (globalvars.dead)
            {
                globalvars.discord_status = "";
            }
            else
            {
                globalvars.discord_status = $"Playing Endless mode ;; wave - {globalvars.wave - 1}"; //its offset for some reason so this is like a shitty fix for it
            }
        }
    }

    private float horiz()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            float movhor = XInputDotNetPure.GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X;
            return movhor * Speed();
        }
        else
        {
            if (Input.GetKey((KeyCode)globalvars.keybinds[2]) && Input.GetKeyDown((KeyCode)globalvars.keybinds[3]))
            {
                return 0;
            }
            if (Input.GetKey((KeyCode)globalvars.keybinds[2]))
            {
                return -1 * Speed();
            }
            else if (Input.GetKey((KeyCode)globalvars.keybinds[3]))
            {
                return 1 * Speed();
            }
            else
            {
                return 0;
            }
        }
    }

    private float vert()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            float movvert = XInputDotNetPure.GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y;
            return movvert * Speed();
        }
        else
        {
            if (Input.GetKey((KeyCode)globalvars.keybinds[0]) && Input.GetKeyDown((KeyCode)globalvars.keybinds[1]))
            {
                return 0;
            }
            if (Input.GetKey((KeyCode)globalvars.keybinds[1]))
            {
                return -1 * Speed();
            }
            else if (Input.GetKey((KeyCode)globalvars.keybinds[0]))
            {
                return 1 * Speed();
            }
            else
            {
                return 0;
            }
        }
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            if (globalvars.cantpause) return;
            if (globalvars.waituntilnobuttonspressed) return;
            if (globalvars.dead) return;
            switch (SceneManager.GetActiveScene().buildIndex)
            {
                case 2:
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    AudioListener.pause = true;
                    break;
                case 5:
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    AudioListener.pause = true;
                    break;
                case 6:
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    AudioListener.pause = true;
                    break;
                case 7:
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    AudioListener.pause = true;
                    break;
                case 8:
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    AudioListener.pause = true;
                    break;
                case 9:
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    AudioListener.pause = true;
                    break;
                case 11:
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    AudioListener.pause = true;
                    break;
                default:
                    break;
            }
        }
    }

    private void Update()
    {
        if (globalvars.waituntilnobuttonspressed)
        {
            if (!controllerutils.controlleranykeypressed())
            {
                globalvars.waituntilnobuttonspressed = false;
            }
        }
        if (globalvars.waittillkeyuppause)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Released || Input.GetKeyUp((KeyCode)globalvars.keybinds[9]))
            {
                globalvars.cantpause = false;
                globalvars.waittillkeyuppause = false;
            }
        }
        if (globalvars.doorinteracttimer > 0)
        {
            globalvars.doorinteracttimer = globalvars.doorinteracttimer - Time.deltaTime;
        } 
        if (timergunswitchtiemr > 0)
        {
            timergunswitchtiemr = timergunswitchtiemr - Time.deltaTime;
        }
        if (globalvars.uiopennclosetimer > 0)
        {
            globalvars.uiopennclosetimer = globalvars.uiopennclosetimer - Time.deltaTime;
        }
        if (timer6 > 0)
        {
            timer6 = timer6 - Time.deltaTime;
        }else { }

        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed && !globalvars.cantpause && !globalvars.dead && !globalvars.waituntilnobuttonspressed)
            {
                if (globalvars.paused) //unpause
                {
                    if (pause_buttonstate == 0)
                    {
                        uicontrollerbrowse.disabled = true;
                        Cursor.visible = false;
                        cursor.SetActive(true);
                        globalvars.paused = false;
                        pausemenu.SetActive(false);
                        globalvars.canmove = true;
                        Time.timeScale = 1;
                        pause_buttonstate = 1;
                        pauseunpausegamevol();
                    }
                }
                else //pause
                {
                    if (pause_buttonstate == 0)
                    {
                        uicontrollerbrowse.disabled = false;
                        Cursor.visible = false;
                        cursor.SetActive(false);
                        globalvars.paused = true;
                        globalvars.canmove = false;
                        Cursor.lockState = CursorLockMode.None;
                        pausemenu.SetActive(true);
                        Time.timeScale = 0;
                        pause_buttonstate = 1;
                        pauseunpausegamevol();
                    }
                }
            }else if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Released)
            {
                pause_buttonstate = 0;
            }
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed && !globalvars.paused && !globalvars.reloading)// 0 none, 1 = glock, 2 = shotgun, 3 = ar , 4 = katana
            {
                if (timergunswitchtiemr <= 0)
                {
                    switchgun();
                    timergunswitchtiemr = 0.2f;
                }
            }
        }
        else
        {
            if (Input.GetKeyDown((KeyCode)globalvars.keybinds[9]) && !globalvars.cantpause && !globalvars.dead && !globalvars.waituntilnobuttonspressed)
            {
                if (globalvars.paused) //unpause
                {
                    Cursor.visible = false;
                    cursor.SetActive(true);
                    globalvars.paused = false;
                    Time.timeScale = 1f;
                    pausemenu.SetActive(false);
                    pauseunpausegamevol();
                }
                else //pause
                {
                    Cursor.visible = true;
                    cursor.SetActive(false);
                    globalvars.paused = true;
                    Cursor.lockState = CursorLockMode.None;
                    Time.timeScale = 0f;
                    pausemenu.SetActive(true);
                    pauseunpausegamevol();
                }
            }
            if (Input.GetKeyDown((KeyCode)globalvars.keybinds[7]) && !globalvars.paused && !globalvars.reloading)// 0 none, 1 = glock, 2 = shotgun, 3 = ar , 4 = katana
            {
                switchgun();
            }
        }

        if (globalvars.tutorial_endless_mode_showed)
        {
            if (SceneManager.GetActiveScene().buildIndex == 5 || SceneManager.GetActiveScene().buildIndex == 6 || SceneManager.GetActiveScene().buildIndex == 7)
            {
                if (rungibgunendless)
                {
                    globalvars.equipedgun = 2;
                    switchgun();
                    rungibgunendless = false;
                }
            }
        }
        if (SceneManager.GetActiveScene().buildIndex == 5 || SceneManager.GetActiveScene().buildIndex == 6 || SceneManager.GetActiveScene().buildIndex == 7)
        {
            if (timer5 > 0.5)
            {
                timer5 -= Time.deltaTime;
            }
            else
            {
                if (!regenerating)
                {
                    StartCoroutine(regenerate());
                }
                nearenemy = false;
            }
        }
        if (SceneManager.GetActiveScene().buildIndex != 6 || SceneManager.GetActiveScene().buildIndex != 7)
        {
            if (spawnprotection < 4)
            {
                globalvars.stamina = 1;
                globalvars.health = 100;
                spawnprotection = spawnprotection + Time.deltaTime;
            }
        }else
        {
            spawnprotection = 0;
        }
        if (globalvars.canmove)
        {
            if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
            {
                if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.LeftShoulder == ButtonState.Pressed && SceneManager.GetActiveScene().buildIndex != 9)
                {
                    if (timer4 > 0.2)
                    {
                        if (playerghost != null)
                        {
                            GameObject x = Instantiate(playerghost);
                            x.SetActive(true);
                        }
                        timer4 = 0;
                    }
                    else
                    {
                        timer4 = timer4 + Time.deltaTime;
                    }
                    timer3 = 0;
                    if (timer2 < 0.5f)
                    {
                        timer2 += Time.deltaTime;
                    }
                    else
                    {
                        if (!globalvars.issonicc)
                        {
                            if (globalvars.stamina - 0.05f <= 0)
                            {
                                globalvars.stamina = 0f;
                            }
                            else
                            {
                                globalvars.stamina = globalvars.stamina - 0.05f;
                            }
                        }
                        timer2 = 0;
                    }
                }
                else
                {
                    if (timer4 != 0)
                    {
                        timer4 = 0;
                    }
                    if (timer3 < 1f)
                    {
                        timer3 += Time.deltaTime;
                    }
                    else
                    {
                        if (globalvars.stamina + 0.2 > 1)
                        {
                            if (globalvars.stamina_boost)
                            {
                                if (globalvars.stamina > 1.2f)
                                {
                                    globalvars.stamina = 1.2f;
                                }
                                if (globalvars.stamina < 1)
                                {
                                    globalvars.stamina_boost = false;
                                }
                            }else
                            {
                                globalvars.stamina = 1;
                            }
                        }
                        else if (globalvars.stamina <= 0.8)
                        {
                            globalvars.stamina += 0.2f;
                        }
                        timer3 = 0;
                    }
                }
                float horizontalInput = horiz();
                float verticalInput = vert();

                Vector2 movement = new Vector2(horizontalInput, verticalInput).normalized;

                if (movement != Vector2.zero)
                {
                    if (!globalvars.isincutscene)
                    {
                        player.velocity = movement * Speed();
                    }

                    if (nearenemy && !globalvars.god)
                    {
                        if (timer1 < 0.02f)
                        {
                            timer1 += Time.deltaTime;
                        }
                        else
                        {
                            if (globalvars.health - 2 <= 0)
                            {
                                globalvars.health -= 2;
                                Die();
                            }
                            else
                            {
                                globalvars.health -= 2;
                            }
                            timer1 = 0;
                        }
                    }
                }
                else
                {
                    if (!globalvars.isincutscene)
                    {
                        player.velocity = Vector2.zero;
                        player.transform.position = player.transform.position;
                    }
                }
            }
            else//end
            {
                if (Input.GetKey((KeyCode)globalvars.keybinds[6]) && SceneManager.GetActiveScene().buildIndex != 9)
                {
                    if (timer4 > 0.2)
                    {
                        if (playerghost != null)
                        {
                            GameObject x = Instantiate(playerghost);
                            x.SetActive(true);
                        }
                        timer4 = 0;
                    }
                    else
                    {
                        timer4 = timer4 + Time.deltaTime;
                    }
                    timer3 = 0;
                    if (timer2 < 0.5f)
                    {
                        timer2 += Time.deltaTime;
                    }
                    else
                    {
                        if (!globalvars.issonicc)
                        {
                            if (globalvars.stamina - 0.05f <= 0)
                            {
                                globalvars.stamina = 0f;
                            }
                            else
                            {
                                globalvars.stamina = globalvars.stamina - 0.05f;
                            }
                        }
                        timer2 = 0;
                    }
                }
                else
                {
                    if (timer4 != 0)
                    {
                        timer4 = 0;
                    }
                    if (timer3 < 1f)
                    {
                        timer3 += Time.deltaTime;
                    }
                    else
                    {
                        if (globalvars.stamina + 0.2 > 1)
                        {
                            if (globalvars.stamina_boost)
                            {
                                if (globalvars.stamina > 1.2f)
                                {
                                    globalvars.stamina = 1.2f;
                                }
                                if (globalvars.stamina < 1)
                                {
                                    globalvars.stamina_boost = false;
                                }
                            }
                            else
                            {
                                globalvars.stamina = 1;
                            }
                        }
                        else if (globalvars.stamina <= 0.8)
                        {
                            globalvars.stamina += 0.2f;
                        }
                        timer3 = 0;
                    }
                }
                float horizontalInput = horiz();
                float verticalInput = vert();

                Vector2 movement = new Vector2(horizontalInput, verticalInput).normalized;

                if (movement != Vector2.zero)
                {
                    if (!globalvars.isincutscene)
                    {
                        player.velocity = movement * Speed();
                    }

                    if (nearenemy && !globalvars.god)
                    {
                        if (timer1 < 0.02f)
                        {
                            timer1 += Time.deltaTime;
                        }
                        else
                        {
                            if (globalvars.health - 2 <= 0)
                            {
                                globalvars.health -= 2;
                                Die();
                            }
                            else
                            {
                                globalvars.health -= 2;
                            }
                            timer1 = 0;
                        }
                    }
                }
                else
                {
                    if (!globalvars.isincutscene)
                    {
                        player.velocity = Vector2.zero;
                    }
                }
            }
            if (!globalvars.paused)
            {
                Vector3 offset = mainCamera.transform.position - cursor.transform.position;
                Vector3 desiredPosition = new Vector3(
                    Mathf.Clamp(cursor.transform.position.x / 11, player.transform.position.x - 2, player.transform.position.x + 2),
                    Mathf.Clamp(cursor.transform.position.y / 11, player.transform.position.y - 2, player.transform.position.y + 2),
                    mainCamera.transform.position.z
                );

                float maxDistance = 5f;
                Vector3 clampedOffset = Vector3.ClampMagnitude(offset, maxDistance);
                desiredPosition = player.transform.position + clampedOffset;

                mainCamera.transform.position = new Vector3(desiredPosition.x, desiredPosition.y, -180);
            }
        }
    }
    private void switchgun()
    {
        if (SceneManager.GetActiveScene().buildIndex == 2 || SceneManager.GetActiveScene().buildIndex == 8 || SceneManager.GetActiveScene().buildIndex == 9)
        {
            if (globalvars.inventory.ToArray().Length < 1) { return; }
            if (globalvars.tempeqgun == 0)
            {
                if (globalvars.inventory.Contains(globalvars.items.Glock))
                {
                    bulletcount.transform.parent.gameObject.SetActive(true);
                    globalvars.canshoot = true;
                    globalvars.tempeqgun = 1;
                    gun_shotgun.SetActive(false);
                    gun_glock.SetActive(true);
                }
            }
            else if (globalvars.tempeqgun == 1)
            {
                if (globalvars.inventory.Contains(globalvars.items.Shotgun))
                {
                    bulletcount.transform.parent.gameObject.SetActive(true);
                    globalvars.canshoot = true;
                    globalvars.tempeqgun = 2;
                    gun_shotgun.SetActive(true);
                    gun_glock.SetActive(false);
                }
            }
            else if (globalvars.tempeqgun == 2)
            {
                if (globalvars.inventory.Contains(globalvars.items.Glock))
                {
                    bulletcount.transform.parent.gameObject.SetActive(true);
                    globalvars.canshoot = true;
                    globalvars.tempeqgun = 1;
                    gun_shotgun.SetActive(false);
                    gun_glock.SetActive(true);
                }
            }
        }
        else
        {
            globalvars.equipedgun = (globalvars.equipedgun + 1) % 5;

            globalvars.canshoot = false;

            switch (globalvars.equipedgun)
            {
                case 0:
                    bulletcount.transform.parent.gameObject.SetActive(false);
                    gun_glock.SetActive(false);
                    gun_shotgun.SetActive(false);
                    gun_ar.SetActive(false);
                    if (SceneManager.GetActiveScene().buildIndex == 5)
                    {
                        katana.SetActive(false);
                    }
                    globalvars.canshoot = false;
                    break;
                case 1:
                    if (!globalvars.inventory.Contains(globalvars.items.Glock))
                    {
                        switchgun();
                        return;
                    }
                    bulletcount.transform.parent.gameObject.SetActive(true);
                    gun_glock.SetActive(true);
                    gun_shotgun.SetActive(false);
                    gun_ar.SetActive(false);

                    if (SceneManager.GetActiveScene().buildIndex == 5)
                    {
                        katana.SetActive(false);
                    }
                    globalvars.canshoot = true;
                    break;
                case 2:
                    if (!globalvars.inventory.Contains(globalvars.items.Shotgun))
                    {
                        switchgun();
                        return;
                    }
                    bulletcount.transform.parent.gameObject.SetActive(true);
                    gun_glock.SetActive(false);
                    gun_shotgun.SetActive(true);
                    gun_ar.SetActive(false);
                    if (SceneManager.GetActiveScene().buildIndex == 5)
                    {
                        katana.SetActive(false);
                    }
                    globalvars.canshoot = true;
                    break;
                case 3:
                    if (!globalvars.inventory.Contains(globalvars.items.AR))
                    {
                        switchgun();
                        return;
                    }
                    bulletcount.transform.parent.gameObject.SetActive(true);
                    gun_glock.SetActive(false);
                    gun_shotgun.SetActive(false);
                    gun_ar.SetActive(true);
                    if (SceneManager.GetActiveScene().buildIndex == 5)
                    {
                        katana.SetActive(false);
                    }
                    globalvars.canshoot = true;
                    break;
                case 4:
                    if (!globalvars.inventory.Contains(globalvars.items.Katana))
                    {
                        switchgun();
                        return;
                    }
                    bulletcount.transform.parent.gameObject.SetActive(false);
                    gun_glock.SetActive(false);
                    gun_shotgun.SetActive(false);
                    gun_ar.SetActive(false);
                    katana.SetActive(true);
                    globalvars.canshoot = true;
                    break;
                default:
                    break;
            }
        }
    }
    private void pauseunpausegamevol()
    {
        if (AudioListener.pause)
        {
            AudioListener.pause = false;
        }else
        {
            AudioListener.pause = true;
        }
        return;
    }

    private System.Collections.IEnumerator damaged_anim()
    {
        damageanimating = true;
        player.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0, 0, 1);
        yield return new WaitForSeconds(0.2f);
        player.gameObject.GetComponent<SpriteRenderer>().color = originalcolor;
        damageanimating = false;
    }
}
