using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ghost : MonoBehaviour
{
    public GameObject player;
    public float despawndelay = 0.5f;
    public bool donttp = false;
    private void Start()
    {
        if (!donttp)
        {
            this.transform.position = player.transform.position;
        }
        StartCoroutine("despawn");
    }

    IEnumerator despawn()
    {
        yield return new WaitForSeconds(despawndelay);
        Destroy(this.gameObject);
    }
}
