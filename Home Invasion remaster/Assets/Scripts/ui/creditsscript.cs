using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class creditsscript : MonoBehaviour
{

    private void FixedUpdate()
    {
        Debug.Log(this.gameObject.transform.position.y);
        if (this.gameObject.transform.position.y > 9.1f)
        {
            SceneManager.LoadScene(1);
        }
        else
        {
            this.gameObject.transform.position = new Vector3(this.gameObject.transform.position.x, this.gameObject.transform.position.y + 0.025f, this.gameObject.transform.position.z);
        }
    }
}
