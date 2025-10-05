using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class fadeinoutbasedondistance : MonoBehaviour
{
    private SpriteRenderer[] sprites;
    public GameObject player;
    public float max = 2f;
    private int optimcount;

    private bool islowqual = false;

    public bool lowvis = false;

    private void Start()
    {
        islowqual = PlayerPrefs.GetInt("qualitytype",1) == 2;
        sprites = this.gameObject.GetComponentsInChildren<SpriteRenderer>();
        if (islowqual)
        {
            if (SceneManager.GetActiveScene().buildIndex == 12 || SceneManager.GetActiveScene().buildIndex == 13 || SceneManager.GetActiveScene().buildIndex == 14 || SceneManager.GetActiveScene().buildIndex == 15)
            {
                foreach (SpriteRenderer sprite in sprites)
                {
                    sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.2f);
                }
            }
            else
            {
                foreach (SpriteRenderer sprite in sprites)
                {
                    sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.05f);
                }
            }
            //do magic
        }else
        {
            foreach (SpriteRenderer sprite in sprites)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0);
            }
        }
    }

    private void FixedUpdate()
    {
        if (islowqual)
        {
            return;
        }
        foreach (SpriteRenderer sprite in sprites)
        {
            if (optimcount > 20)
            {
                optimcount = 0;
                Debug.Log("optimcount hit");
                return;
            }
            if (sprite.isVisible)
            {
                float distance = Vector2.Distance(sprite.transform.position, player.transform.position);
                if (distance < 0.5f)
                {
                    optimcount++;
                }
                float normaldistance = Mathf.Clamp01(distance / max);
                if (lowvis)
                {
                    normaldistance = Mathf.Clamp(normaldistance, 0.1f, 1);
                }
                Color newcl = sprite.color;
                newcl.a = 1f - normaldistance;
                sprite.color = newcl;
            }
        }
    }
}