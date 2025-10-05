using UnityEngine;

public class obj : MonoBehaviour
{
	private Rigidbody2D rb;

	private bool isCollided;

	private float timer;

	public float stopTime = 2f;

	private void Start()
	{
		rb = GetComponent<Rigidbody2D>();
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		isCollided = true;
	}

	private void FixedUpdate()
	{
		if (isCollided)
		{
			timer += Time.deltaTime;
			if (timer >= stopTime)
			{
				rb.velocity = Vector2.zero;
				isCollided = false;
				timer = 0f;
			}
		}
	}
}
