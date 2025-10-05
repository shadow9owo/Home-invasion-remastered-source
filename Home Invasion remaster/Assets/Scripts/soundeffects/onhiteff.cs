using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Action
{
    playhitwall,
    playhitwood,
    playhitvendingelec,
    playhitiron
}

public class onhiteff : MonoBehaviour
{
    public AudioSource wall,wood,vendingelec,iron;
    public Action choice;
    private bool hitted = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hitted) return;
        if (collision.collider.tag == "bullet")
        {
            switch (choice)
            {
                case Action.playhitwall:
                    wall.PlayOneShot(wall.clip);
                    break;
                case Action.playhitwood:
                    wood.PlayOneShot(wood.clip);
                    break;
                case Action.playhitvendingelec:
                    vendingelec.PlayOneShot(vendingelec.clip);
                    iron.PlayOneShot(iron.clip);
                    hitted = true;
                    break;
                case Action.playhitiron:
                    iron.PlayOneShot(iron.clip);
                    break;
                default:
                    break;
            }
        }
    }
}
