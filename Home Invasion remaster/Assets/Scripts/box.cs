using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class box : MonoBehaviour
{
    public int health = 1;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "enemy" || collision.collider.tag == "bot")
        {
            if (globalvars.tutorial_endless_mode_showed)
            {
                Destroy(this.gameObject);
            }
        }
        if (collision.collider.tag == "bullet" || collision.collider.tag == "enemy_bullet" && health >= 0)
        {
            health = health - 1;
            if (health <= 0)
            {
                Destroy(this.gameObject);
            }
        }
        else if (collision.collider.tag == "bullet" || collision.collider.tag == "enemy_bullet" && health <= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
