using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class spawner : MonoBehaviour
{
    public GameObject[] spawners;
    public GameObject enemy;

    public bool bot_ffa;

    public bool firstwave = false;

    public GameObject navmesh;

    public Text message;

    int maxzombspawn()
    {
        if (bot_ffa)
        {
            return 1;
        }
        if (firstwave)
        {
            return 1;
        }
        if (globalvars.wave < 25)
        {
            return 2;
        }
        else if (globalvars.wave > 25 &&  globalvars.wave < 50)
        {
            return 4;
        }
        else if (globalvars.wave > 50)
        {
            return 6;
        }
        return 2;
    }

    private void Start()
    {
        Debug.Log(this.gameObject.name);

        foreach (var spawner in spawners) 
        {
            if (spawner)
                for (int i = 0; i < maxzombspawn(); i++)
                {
                    GameObject newEnemy = Instantiate(enemy, spawner.transform.position, Quaternion.identity, navmesh.transform);
                    newEnemy.SetActive(true);
                }
        }
    }

    private void LateUpdate()
    {
        int activeEnemyCount = GameObject.FindGameObjectsWithTag("enemy")
                                  .Count(enemy => enemy.activeSelf);
    }

    void Update()
    {
        if (bot_ffa)
        {

        }
        else
        {
            if (globalvars.zombiesleft <= 0)
            {
                foreach (var spawner in spawners)
                {
                    if (spawner)
                        for (int i = 0; i < maxzombspawn(); i++)
                        {
                            GameObject newEnemy = Instantiate(enemy, spawner.transform.position, Quaternion.identity, navmesh.transform);
                            newEnemy.SetActive(true);
                        }
                }
                if (globalvars.wave != 1)
                {
                    StartCoroutine(utils.send_notification("wave " + globalvars.wave, message));
                }

                int activeEnemyCount = GameObject.FindGameObjectsWithTag("enemy")
                                                  .Count(enemy => enemy.activeSelf);
                globalvars.zombiesleft = activeEnemyCount;
                firstwave = false;
                globalvars.wave++;
            }
        }
    }
}
