using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BOTFFA_AI : MonoBehaviour
{
    public Transform[] nodes;

    public bool isendless = false;

    private Transform tmptransform;

    public GameObject gun; // Reference to the gun GameObject

    public GameObject[] spawnpoints;

    private Vector2 startpos;
    public GameObject player;
    private bool detected = false;
    private NavMeshAgent agent;
    private int aidistance = 5;

    public GameObject bullet;

    private float timer = 0;

    public SpriteRenderer sp;

    private float shootdelay;

    public GameObject bulspawn;

    private float timer1 = 1;

    private GameObject target;

    private int health = 100;
    private int ammo = 30;
    public GameObject zombieghost;
    private GameObject closest_obj = null;

    private bool damageanimating;

    private void Shoot()
    {
        if (timer1 > 0) return;
        if (shootdelay < 0)
        {
            if (ammo - 1 == 0)
            {
                shootdelay = 4.7f;
                ammo = 30;
                return;
            }
            else
            {
                if (utils.inttodiffstring(globalvars.botdiff) == "normal")
                {
                    shootdelay = 0.14f;
                }
                else if (utils.inttodiffstring(globalvars.botdiff) == "hard")
                {
                    shootdelay = 0.09f;
                }
                else
                {
                    shootdelay = 999.00f;
                }
            }
            var bulletInstance = Instantiate(bullet, bulspawn.transform.position, Quaternion.identity);
            bulletInstance.SetActive(true);
            Vector3 direction = (closest_obj.transform.position - bulletInstance.transform.position).normalized;
            bulletInstance.transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);
            Rigidbody2D rb = bulletInstance.GetComponent<Rigidbody2D>();
            rb.velocity = direction * 10;
            ammo--;
        }
        else
        {
            shootdelay -= Time.deltaTime;
        }
        return;
    }

    private void Start()
    {
        Debug.Log(globalvars.botdiff);
        switch (globalvars.botdiff)
        {
            case 1:
                aidistance = 7;
                timer1 = 1;
                break;
            case 2:
                aidistance = 15;
                timer1 = 0;
                break;
            default:
                break;
        }
        startpos = transform.position;
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        gun.GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("enemy"))
        {
            Physics2D.IgnoreCollision(this.gameObject.GetComponent<Collider2D>(), collision.collider, true);
        }
        if (collision.collider.CompareTag("bullet") || collision.collider.CompareTag("enemy_bullet"))
        {
            if (!damageanimating)
            {
                StartCoroutine(damaged_anim());
            }
            health = health - 20;

            if (!detected)
            {
                detected = true;
            }

            if (health <= 0)
            {
                int gameobjectint;
                gameobjectint = Random.Range(0, spawnpoints.Length);
                this.gameObject.transform.position = spawnpoints[gameobjectint].transform.position;
                health = 100;
                ammo = 30;

                switch (globalvars.botdiff)
                {
                    case 1:
                        timer1 = 1;
                        break;
                    case 2:
                        timer1 = 0;
                        break;
                    default:
                        break;
                }
                if (collision.collider.CompareTag("bullet"))
                {
                    globalvars.mp_enemieskilled = globalvars.mp_enemieskilled + 1;
                    if (globalvars.stamina + 0.2f > 1)
                    {
                        globalvars.stamina = 1;
                    }else
                    {
                        globalvars.stamina = globalvars.stamina + 0.2f;
                    }
                    globalvars.totalammo = globalvars.totalammo + 30;
                    globalvars.ffascore = globalvars.ffascore + 100 + Random.Range(1, 25);
                    if (globalvars.health + 20 > 100)
                    {
                        globalvars.health = 100;
                    }
                    else
                    {
                        globalvars.health = globalvars.health + 20;
                    }
                    if (globalvars.botdiff != 0)
                    {
                        if (PlayerPrefs.GetString("mp_totalkills", "") == "")
                        {
                            PlayerPrefs.SetString("mp_totalkills", Encryption.EncryptString("1", globalvars.key));
                        }
                        else
                        {
                            int tmpint;
                            string tmpstr = Encryption.DecryptString(PlayerPrefs.GetString("mp_totalkills"), globalvars.key);
                            System.Int32.TryParse(tmpstr, out tmpint);
                            tmpint = tmpint + 1;
                            tmpstr = Encryption.EncryptString(tmpint.ToString(), globalvars.key);
                            PlayerPrefs.SetString("mp_totalkills", tmpstr);
                            globalvars.kills = globalvars.kills + 1;
                        }
                    }
                }
            }
        }
        if (collision.collider.CompareTag("katanablade"))
        {
            if (!globalvars.endless_mode_isinshop)
            {
                health = -1;
                globalvars.zombiesleft--;
                globalvars.mana += 20;
                PlayerPrefs.SetInt("totalkills", PlayerPrefs.GetInt("totalkills") + 1);
                movement.nearenemy = false;
            }
        }
    }

    private void OnDestroy()
    {
        movement.nearenemy = false;
    }

    private void Update()
    {
        if (globalvars.paused) { agent.enabled = false; return; }
        if (!globalvars.paused) { agent.enabled = true; }
        if (timer1 >= 0)
        {
            timer1 = timer1 - Time.deltaTime;
        }
        if (agent.transform.rotation != Quaternion.identity)
        {
            agent.transform.rotation = Quaternion.identity;
        }
        if (agent.velocity.magnitude > 0.5f)
        {
            if (timer < 0.2f)
            {
                timer += Time.deltaTime;
            }
            else
            {
                GameObject x = Instantiate(zombieghost);
                x.transform.position = agent.transform.position;
                x.SetActive(true);
                timer = 0;
            }
        }
        if (globalvars.botdiff == 0)
        {
            
        }
        else
        {
            UpdateClosestObject();
            if (closest_obj != null)
            {
                Vector3 direction = closest_obj.transform.position - gun.transform.position;

                gun.transform.rotation = Quaternion.LookRotation(Vector3.forward, direction.normalized);
            }
            if (closest_obj != null)
            {
                Vector3 direction = closest_obj.transform.position - gun.transform.position;
                gun.transform.rotation = Quaternion.LookRotation(Vector3.forward, direction.normalized);
                try
                {
                    RotateGunTowards(closest_obj.transform.position);
                }
                catch { }
            }

            Vector3 direction1 = (closest_obj.transform.position - bulspawn.transform.position).normalized;
            RaycastHit2D ray = Physics2D.Raycast(bulspawn.transform.position, direction1, aidistance);

            if (ray.collider != null && (ray.collider.CompareTag("bot") || ray.collider.CompareTag("Player")))
            {
                Shoot();
                try
                {
                    agent.SetDestination(closest_obj.transform.position);
                }catch { }
            }
            else
            {
                int nodeint;
                nodeint = Random.Range(0, nodes.Length);
                try
                {
                    agent.SetDestination(nodes[nodeint].transform.position);
                }
                catch { }
            }
        }
    }

    private void RotateGunTowards(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - gun.transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        gun.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        Vector3 position = transform.parent.position;
        Vector3 mousePosition = targetPosition;
        mousePosition.z = 0f;
        direction = (mousePosition - position).normalized;

        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (mousePosition.x > position.x)
        {
            sp.flipY = false;
            gun.transform.localPosition = new Vector3(-0.001f, -0.0128f, 0f); // Adjusted position for flipped rotation
        }
        else
        {
            sp.flipY = true;
            gun.transform.localPosition = new Vector3(-0.001f, -0.0128f, 0f);
        }
    }

    private void UpdateClosestObject()
    {
        GameObject[] potentialTargets = GameObject.FindGameObjectsWithTag("Player");
        GameObject[] enemyTargets = GameObject.FindGameObjectsWithTag("bot");

        List<GameObject> allTargets = new List<GameObject>();
        allTargets.AddRange(potentialTargets);
        allTargets.AddRange(enemyTargets);

        float closestDistance = Mathf.Infinity;
        GameObject newClosestObj = null;

        foreach (var target in allTargets)
        {
            if (target != this.gameObject)
            {
                float distance = distancecalc(target);
                if (distance + 1.5f < closestDistance)
                {
                    closestDistance = distance;
                    newClosestObj = target;
                }
            }
        }

        if (closest_obj != null && Vector3.Distance(transform.position, closest_obj.transform.position) > aidistance)
        {
            closest_obj = null;
        }

        closest_obj = newClosestObj;
        return;
    }


    private float distancecalc(GameObject gameObject)
    {
        return Vector3.Distance(gameObject.transform.position, transform.position);
    }

    private System.Collections.IEnumerator damaged_anim()
    {
        damageanimating = true;
        agent.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0, 0, 1);
        yield return new WaitForSeconds(0.2f);
        agent.gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        damageanimating = false;
    }
}