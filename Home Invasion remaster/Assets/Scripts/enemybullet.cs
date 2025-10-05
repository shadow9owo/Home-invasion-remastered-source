using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemybullet : MonoBehaviour
{
    public AudioSource sfx;

    private Vector3 vel;

    private Rigidbody2D rb;

    private void Start()
    {
        GameObject g = Instantiate(sfx.gameObject);
        g.SetActive(true);
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        vel = rb.velocity;
    }

    private void Update()
    {
        rb.velocity = vel;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "wall" || collision.collider.tag == "box")
        {
            Destroy(this.gameObject);
        }
        else if (collision.collider.tag == "Player")
        {
            Destroy(this.gameObject);
        }
        else if (collision.collider.tag == "enemy")
        {
            Destroy(this.gameObject);
        }
    }
}
