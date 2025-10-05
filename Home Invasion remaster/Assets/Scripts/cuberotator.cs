using UnityEngine;

public class cuberotator : MonoBehaviour
{
	public float yRotationSpeed = 20f;

	public float zRotationSpeed = 10f;

	private void Update()
	{
		base.transform.Rotate(Vector3.up, yRotationSpeed * Time.deltaTime);
		base.transform.Rotate(Vector3.forward, zRotationSpeed * Time.deltaTime);
	}
}
