using UnityEngine;

public class gunrot : MonoBehaviour
{
    private SpriteRenderer sp;

    public GameObject cursor;

    private Transform gunTransform;

    private void Start()
    {
        sp = this.GetComponent<SpriteRenderer>();
        gunTransform = this.GetComponent<Transform>();
    }

    private void Update()
    {

        if (!globalvars.paused && globalvars.canmove)
        {
            Vector3 position = transform.parent.position;
            Vector3 mousePosition = cursor.transform.position;
            mousePosition.z = 0f;
            Vector3 direction = (mousePosition - position).normalized;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            gunTransform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            if (mousePosition.x > position.x)
            {
                gunTransform.localRotation = Quaternion.Euler(0, 0, angle);
                sp.flipY = false;
                gunTransform.localPosition = new Vector3(0.0195f, -0.0107f, 0f); // Adjusted position for flipped rotation
            }
            else
            {
                gunTransform.localRotation = Quaternion.Euler(0, 0, angle);
                sp.flipY = true;
                gunTransform.localPosition = new Vector3(-0.0212f, -0.0107f, 0f);
            }
        }
    }
}
