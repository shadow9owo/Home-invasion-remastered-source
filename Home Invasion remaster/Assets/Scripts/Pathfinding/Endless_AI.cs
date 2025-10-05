using UnityEngine;
using UnityEngine.AI;

public class Endless_AI : MonoBehaviour
{
    public Transform[] nodes;

    public bool isendless = false;

    private Transform tmptransform;

    private Vector2 startpos;
    public GameObject player;
    private bool detected = false;
    private NavMeshAgent agent;
    public int aidistance = 5;
    public int health = 5;
    private bool counting = false;
    private float timer1;
    private float timer4 = 2;
    private float timer2 = 0;
    private float timer3 = 0;
    public GameObject zombieghost;

    private int animint = 0;

    public SpriteRenderer sp;

    public Texture2D idle;

    public Texture2D[] walk_down;
    public Texture2D[] walk_up;
    public Texture2D[] walk_left;
    public Texture2D[] walk_right;

    public Texture2D[] attack_down;
    public Texture2D[] attack_up;
    public Texture2D[] attack_left;
    public Texture2D[] attack_right;

    private Vector3 previousPosition;

    private bool nearplayer = false;

    private bool damageanimating;

    private void Start()
    {
        previousPosition = transform.position;
        startpos = transform.position;
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            nearplayer = true;
        }
        if (collision.collider.CompareTag("enemy"))
        {
            Physics2D.IgnoreCollision(this.gameObject.GetComponent<Collider2D>(), collision.collider, true);
        }
        if (collision.collider.CompareTag("bullet"))
        {
            Destroy(collision.collider.gameObject);
        }
        if (collision.collider.CompareTag("katanablade"))
        {
            if (!globalvars.endless_mode_isinshop)
            {
                health = -1;
                movement.nearenemy = false;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            nearplayer = true;
        }
        if (collision.collider.CompareTag("enemy"))
        {
            Physics2D.IgnoreCollision(this.gameObject.GetComponent<Collider2D>(), collision.collider, true);
        }
        if (collision.collider.CompareTag("bullet"))
        {
            if (!damageanimating)
            {
                StartCoroutine(damaged_anim());
            }
            health--;

            if (!detected)
            {
                detected = true;
            }

            if (health <= 0)
            {
                movement.nearenemy = false;
                globalvars.mana += 20;
                PlayerPrefs.SetInt("totalkills", PlayerPrefs.GetInt("totalkills") + 1);
                nearplayer = false;
                Destroy(this.gameObject);
                globalvars.kills = globalvars.kills + 1;
            }
        }
        if (collision.collider.CompareTag("katanablade"))
        {
            if (!globalvars.endless_mode_isinshop)
            {
                health = -1;
                globalvars.mana += 20;
                PlayerPrefs.SetInt("totalkills", PlayerPrefs.GetInt("totalkills") + 1);
                movement.nearenemy = false;
            }
        }
    }

    private int direction()
    {
        Vector3 currentPosition = transform.position;
        Vector3 movementDirection = currentPosition - previousPosition;

        previousPosition = currentPosition;

        if (Mathf.Abs(movementDirection.x) > Mathf.Abs(movementDirection.y))
        {
            if (movementDirection.x > 0)
            {
                return 4;
            }
            else
            {
                return 3;
            }
        }
        else
        {
            if (movementDirection.y > 0)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }
    }

    private void OnDestroy()
    {
        movement.nearenemy = false;
        globalvars.zombiesleft = globalvars.zombiesleft - 1;
    }

    private void Update()
    {
        if (globalvars.tutorial_endless_mode_showed)
        {
            if (distancecalc() < aidistance)
            {
                detected = true;
            }
            if (globalvars.shopzone)
            {
                detected = false;
                if (agent.remainingDistance < 0.5f)
                {
                    tmptransform = nodes[Random.Range(0, nodes.Length)];
                    agent.SetDestination(tmptransform.position);
                }
            }
            else
            {
                if (!detected)
                {
                    if (tmptransform == null)
                    {
                        tmptransform = nodes[Random.Range(0, nodes.Length)];
                        agent.SetDestination(tmptransform.position);
                    }
                    if (agent.remainingDistance < 0.5f)
                    {
                        tmptransform = nodes[Random.Range(0, nodes.Length)];
                        agent.SetDestination(tmptransform.position);
                    }
                }
                else
                {
                    if (distancecalc() < aidistance)
                    {
                        agent.ResetPath();
                        agent.SetDestination(player.transform.position);
                    }
                }
            }

            if (agent != null)
            {
                if (agent.transform.rotation != Quaternion.identity)
                {
                    agent.transform.rotation = Quaternion.identity;
                }
                if (agent.velocity.magnitude > 0.5f)
                {
                    if (timer3 < 0.2f)
                    {
                        timer3 += Time.deltaTime;
                    }
                    else
                    {
                        GameObject x = Instantiate(zombieghost);
                        x.transform.position = agent.transform.position;
                        x.SetActive(true);
                        timer3 = 0;
                    }
                }
            }
            if ((globalvars.onstairs || globalvars.shopzone) && !counting)
            {
                counting = true;
            }
            else if ((globalvars.onstairs || globalvars.shopzone) && counting)
            {
                timer2 += Time.deltaTime;
                if (timer2 >= 2f)
                {
                    if (isendless)
                    {
                        detected = false;
                        agent.SetDestination(nodes[Random.Range(0, nodes.Length)].position);
                        counting = false;
                        timer2 = 0;
                    }
                    else
                    {
                        detected = false;
                        agent.SetDestination(startpos);
                        counting = false;
                        timer2 = 0;
                    }
                }
            }
        }
    }

    private float distancecalc()
    {
        return Vector3.Distance(player.transform.position, transform.position);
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
