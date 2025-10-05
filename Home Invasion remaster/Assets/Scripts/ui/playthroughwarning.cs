using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class playthroughwarning : MonoBehaviour
{
    private Button yes, no;
    // Start is called before the first frame update
    void Start()
    {
        foreach (var item in GetComponentsInChildren<Button>())
        {
            switch (item.name)
            {
                case "yes":
                    yes = item;
                    break;
                case "no":
                    no = item;
                    break;
                default:
                    break;
            }
        }
        yes.onClick.AddListener(() => Event(1));
        no.onClick.AddListener(() => Event(2));
    }
    public void Event(int type)
    {
        switch (type)
        {
            case 1:
                PlayerPrefs.SetInt("playwarn", 1);
                SceneManager.LoadScene(2);
                break;
            case 2:
                this.gameObject.SetActive(false);
                break;
            default:
                break;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
