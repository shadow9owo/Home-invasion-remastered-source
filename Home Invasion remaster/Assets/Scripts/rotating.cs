using UnityEngine;
using UnityEngine.UI;

public class rotating : MonoBehaviour
{
	public float minAngle = -15f;

	public float maxAngle = 15f;

	public float rotationSpeed = 5f;

	private float currentAngle;

	private bool rotateClockwise = true;

	private Text textComponent;

	private void Start()
	{
		textComponent = GetComponent<Text>();
	}

	private void Update()
	{
		currentAngle += ((!rotateClockwise) ? (0f - rotationSpeed) : rotationSpeed);
		if (currentAngle >= maxAngle)
		{
			rotateClockwise = false;
		}
		else if (currentAngle <= minAngle)
		{
			rotateClockwise = true;
		}
		textComponent.transform.rotation = Quaternion.Euler(0f, 0f, currentAngle);
	}
}
