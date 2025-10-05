using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class katanarot : MonoBehaviour
{
    public GameObject centerObject;
    public GameObject targetObject;
    public Transform gunTransform;
    public SpriteRenderer sp;
    public float distanceFromMiddleX = 2f;

    public float rotationSpeed = 60f;

    private void Start()
    {
        sp = GetComponent<SpriteRenderer>();
        gunTransform = GetComponent<Transform>();
    }

    void Update()
    {
        if (centerObject == null || targetObject == null)
        {
            Debug.LogError("Center object or target object is not assigned!");
            return;
        }

        Vector3 centerPosition = centerObject.transform.position;
        Vector3 targetPosition = targetObject.transform.position;

        // Calculate direction from centerObject to targetObject
        Vector3 directionToTarget = (targetPosition - centerPosition).normalized;

        // Calculate position for the gun relative to the centerObject, staying away from the middle by 'distanceFromCenter' on the x-axis
        Vector3 desiredPosition = centerPosition + directionToTarget * distanceFromMiddleX;

        // Rotate the gun towards the targetObject
        Vector3 directionToTargetAdjusted = (targetPosition - desiredPosition).normalized;
        float angle = Mathf.Atan2(directionToTargetAdjusted.y, directionToTargetAdjusted.x) * Mathf.Rad2Deg;
        gunTransform.rotation = Quaternion.Euler(0, 0, angle);

        // Position the gun
        gunTransform.position = desiredPosition;

        // Adjust sprite flip based on direction
        sp.flipY = directionToTargetAdjusted.x < 0;
    }
}
