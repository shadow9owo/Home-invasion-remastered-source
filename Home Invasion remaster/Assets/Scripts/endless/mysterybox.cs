using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XInputDotNetPure;

public class mysterybox : MonoBehaviour
{
    public SpriteRenderer mysterybox_sp;

    public GameObject[] itemObjects;

    public Texture2D[] animations;

    public Texture2D idle;

    private float timer1; // boxdelay;

    private float timer2; // animate4timer

    public Text message;

    public AudioSource opening_sfx;

    private float anim_time = 7.9f;

    private bool near = false;

    private bool played = false;

    private Dictionary<GameObject, globalvars.items> itemMapping;

    private void Start()
    {
        itemMapping = new Dictionary<GameObject, globalvars.items>
        {
            { itemObjects[0], globalvars.items.Shoes },
            { itemObjects[1], globalvars.items.Shotgun },
            { itemObjects[2], globalvars.items.AR },
            { itemObjects[3], globalvars.items.Katana }
        };
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) near = true;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) near = false;
        played = false;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) near = true;
    }

    public IEnumerator mysteryboxanimation()
    {
        int item_int = 0;
        foreach (Texture2D a in animations)
        {
            yield return new WaitForSeconds(0.1f);
            mysterybox_sp.sprite = Sprite.Create(a, new Rect(0, 0, a.width, a.height), new Vector2(0.5f, 0.5f));
        }

        opening_sfx.Play();
        while (timer2 < anim_time)
        {
            foreach (var b in itemObjects)
            {
                b.SetActive(false);
            }
            itemObjects[item_int].SetActive(true);
            item_int = (item_int + 1) % itemObjects.Length;
            timer2 += Time.deltaTime;

            yield return new WaitForSeconds(0.2f);
            timer2 += 0.2f;
        }
        timer2 = 0;
        awardmysterybox();
        yield return new WaitForSeconds(0.5f);

        foreach (var b in itemObjects)
        {
            b.SetActive(false);
        }

        for (int i = animations.Length - 1; i >= 0; i--)
        {
            yield return new WaitForSeconds(0.1f);
            mysterybox_sp.sprite = Sprite.Create(animations[i], new Rect(0, 0, animations[i].width, animations[i].height), new Vector2(0.5f, 0.5f));
        }
        yield return new WaitForSeconds(0.2f);
        mysterybox_sp.sprite = Sprite.Create(idle, new Rect(0, 0, idle.width, idle.height), new Vector2(0.5f, 0.5f));
    }

    private void awardmysterybox()
    {
        int itemIndex = Random.Range(0, itemObjects.Length);
        globalvars.items item = itemMapping[itemObjects[itemIndex]];

        if (item == globalvars.items.Katana)
        {
            Random.InitState((int)System.DateTime.Now.Ticks);
            int verifyx = Random.Range(0, 15);
            if (verifyx == 0)
            {
                if (globalvars.inventory.Contains(globalvars.items.Katana))
                {
                    foreach (var b in itemObjects)
                    {
                        b.SetActive(false);
                    }
                    itemObjects[itemIndex].SetActive(true);
                    StartCoroutine(utils.send_notification("WOW youre actually very lucky but you already have this gun so yea.", message));
                }
                else
                {
                    foreach (var b in itemObjects)
                    {
                        b.SetActive(false);
                    }
                    itemObjects[itemIndex].SetActive(true);
                    StartCoroutine(utils.send_notification("WOW youre lucky.", message));
                    globalvars.inventory.Add(globalvars.items.Katana);
                }
            }
        }
        else if (item == globalvars.items.AR)
        {
            foreach (var b in itemObjects)
            {
                b.SetActive(false);
            }
            itemObjects[itemIndex].SetActive(true);
            if (globalvars.inventory.Contains(globalvars.items.AR))
            {
                StartCoroutine(utils.send_notification("you already have this gun.", message));
            }
            else
            {
                StartCoroutine(utils.send_notification("youve won an ar-15 congrats.", message));
                globalvars.inventory.Add(globalvars.items.AR);
            }
        }
        else if (item == globalvars.items.Shoes)
        {
            foreach (var b in itemObjects)
            {
                b.SetActive(false);
            }
            itemObjects[itemIndex].SetActive(true);
            if (globalvars.bonusspeed == 3)
            {
                StartCoroutine(utils.send_notification("you already have this item or gun.", message));
            }
            else
            {
                StartCoroutine(utils.send_notification("youve won shoes congrats.", message));
                globalvars.bonusspeed = 3;
            }
        }
        else
        {
            foreach (var b in itemObjects)
            {
                b.SetActive(false);
            }
            itemObjects[itemIndex].SetActive(true);
            if (globalvars.inventory.Contains(item))
            {
                StartCoroutine(utils.send_notification("you already have this item or gun.", message));
            }
            else
            {
                StartCoroutine(utils.send_notification("youve won " + item + " congrats.", message));
                globalvars.inventory.Add(item);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            if (near && !played)
            {
                StartCoroutine(utils.send_notification("Press A to pay 500 mana and use this mysterybox to have a chance to get a gun or an item for cheaper.", message));
                played = true;
            }
            if (near && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && globalvars.mana >= 500 && timer1 <= 0)
            {
                timer1 = 2;
                globalvars.mana -= 500;
                StartCoroutine(mysteryboxanimation());
            }
            if (timer1 > 0)
            {
                timer1 -= Time.deltaTime;
            }
        }
        else
        {
            if (near && !played)
            {
                StartCoroutine(utils.send_notification("Press " + System.Enum.GetName(typeof(KeyCode), globalvars.keybinds[4]) + " to pay 500 mana and use this mysterybox to have a chance to get a gun or an item for cheaper.", message));
                played = true;
            }
            if (near && Input.GetKeyDown((KeyCode)globalvars.keybinds[4]) && globalvars.mana >= 500 && timer1 <= 0)
            {
                timer1 = 2;
                globalvars.mana -= 500;
                StartCoroutine(mysteryboxanimation());
            }
            if (timer1 > 0)
            {
                timer1 -= Time.deltaTime;
            }
        }
    }
}