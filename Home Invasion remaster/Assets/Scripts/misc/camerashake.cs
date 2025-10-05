using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class camerashake : MonoBehaviour
{
    private Transform CamTransform;

    private void Start()
    {
        CamTransform = this.GetComponent<Transform>();
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float xOffset = Random.Range(-1f, 1f) * magnitude;
            float yOffset = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(CamTransform.transform.position.x + xOffset, CamTransform.transform.position.y + yOffset, CamTransform.transform.position.z); //its this line

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            globalvars.canmove = true;
        }
    }
}
