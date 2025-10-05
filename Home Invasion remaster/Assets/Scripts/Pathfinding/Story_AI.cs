using UnityEngine.AI;
using UnityEngine;

public class Story_AI : MonoBehaviour
{
    private bool detected = false;
    public int health = 5;
    public int aidistance = 8;
    public GameObject zombieghost;
    public GameObject player;
    private Vector3 startpos;
    private NavMeshAgent agent;
    private bool counting;
    private float timer1 = 0;
    private float timer2 = 0;
    private bool damageanimating = false;

    private Color originalcolor;

    private void Start()
    {
        originalcolor = this.gameObject.GetComponent<SpriteRenderer>().color;
        startpos = transform.position;
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("enemy"))
        {
            Physics2D.IgnoreCollision(this.gameObject.GetComponent<Collider2D>(), collision.collider, true);
        }
        if (collision.collider.CompareTag("bullet"))
        {
            health--;

            if (!detected)
            {
                detected = true;
            }

            if (health <= 0)
            {
                movement.nearenemy = false;
                Destroy(gameObject);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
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
                globalvars.kills = globalvars.kills + 1;
                movement.nearenemy = false;
                globalvars.zombiesleft--;
                globalvars.mana += 20;
                PlayerPrefs.SetInt("totalkills", PlayerPrefs.GetInt("totalkills") + 1);
                Destroy(gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        movement.nearenemy = false;
    }

    private void FixedUpdate()
    {
        if (!globalvars.onstairs && distancecalc() < aidistance)
        {
            detected = true;
        }else
        {
            detected = false;
        }
    }

    private void Update()
    {
        if (globalvars.paused) { agent.enabled = false; return; }
        if (!globalvars.paused) { agent.enabled = true; }
        if (!detected && !counting) { return; }
        if (globalvars.onstairs || distancecalc() > aidistance && !counting)
        {
            counting = true;
        }
        if (counting)
        {
            if (timer1 > 3)
            {
                detected = false;
                if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 11 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 12 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 13 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 14 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 15)
                {

                }else
                {
                    agent.SetDestination(startpos);
                }
                timer1 = 0;
                counting = false;
            }else
            {
                timer1 = timer1 + Time.deltaTime;
            }
        }
        if (detected)
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 11 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 12 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 13 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 14 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 15)
            {
                Vector3 targetPosition = player.transform.position;
                Vector3 currentPosition = agent.transform.position;
                Vector3 newPosition = Vector3.Lerp(currentPosition, targetPosition, 1 * Time.deltaTime);

                var step = agent.speed * Time.deltaTime;
                transform.position = Vector3.MoveTowards(transform.position, player.transform.position, step);
            }
            else
            {
                agent.SetDestination(player.transform.position);
            }
        }
    }

    private void LateUpdate()
    {
        if (distancecalc() > 20) { return; }
        if (agent != null)
        {
            if (agent.transform.rotation != Quaternion.identity)
            {
                agent.transform.rotation = Quaternion.identity;
            }
            if (agent.velocity.magnitude > 0.5f)
            {
                if (timer2 < 0.2f)
                {
                    timer2 += Time.deltaTime;
                }
                else
                {
                    GameObject x = Instantiate(zombieghost);
                    x.transform.position = agent.transform.position;
                    x.SetActive(true);
                    timer2 = 0;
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
        agent.gameObject.GetComponent<SpriteRenderer>().color = originalcolor;
        damageanimating = false;
    }
}
