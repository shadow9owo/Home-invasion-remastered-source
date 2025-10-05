using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class smoothmove : MonoBehaviour
{
    public bool acceleration;
    public float speed;

    private bool skip = false;

    public bool skipdis;

    public float min_speed;
    public float max_speed;
    private float currentspeed;

    public Vector3 target;

    private void Start()
    {
        if (skipdis)
        {
            skip = globalvars.skipmenuanim;
        }
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1 && skip)
        {
            this.transform.position = target;
            return;
        }else
        {
            float distance = Vector3.Distance(transform.position, target);
            if (acceleration)
            {
                float t = Mathf.Clamp01(distance / max_speed);
                t = t * t * (3f - 2f * t);
                currentspeed = Mathf.Lerp(min_speed, max_speed, t);
            }
            else
            {
                currentspeed = max_speed;
            }
            Vector3 z = new Vector3(target.x, target.y, transform.position.z);
            this.transform.position = Vector3.MoveTowards(this.transform.position, z, currentspeed * Time.deltaTime);
        }
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            if (Vector2.Distance(this.transform.position, target) < 1)
            {
                globalvars.skipmenuanim = true;
            }
        }
    }
}
