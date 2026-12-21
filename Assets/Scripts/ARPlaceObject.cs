using UnityEngine;

using UnityEngine.XR.ARFoundation;

using UnityEngine.XR.ARSubsystems;

using System.Collections.Generic;

public class ARPlaceObject : MonoBehaviour

{

    [SerializeField] private GameObject placementPrefab;

    [SerializeField] private ARRaycastManager raycastManager;

    private GameObject placedObject;
    private Vector3 targetPosition;

    [SerializeField] private float moveSpeed = 0.5f;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        // Keep moving the placed object toward the current target
        if (placedObject != null)
        {
            placedObject.transform.position =
                Vector3.MoveTowards(
                    placedObject.transform.position,
                    targetPosition,
                    moveSpeed * Time.deltaTime
                );
        }

        // Stop here if no fingers are touching the screen
        if (Input.touchCount == 0)
        {
            return;
        }

        // Get the first finger touching the screen
        Touch touch = Input.GetTouch(0);

        // Only react at the very beginning of a new touch
        if (touch.phase != TouchPhase.Began)
        {
            return;
        }

        // Check whether the tap hit a valid detected AR plane
        if (raycastManager.Raycast(
            touch.position,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            // Get the position and rotation of the first valid hit
            Pose hitPose = hits[0].pose;

            // If the object has not been created yet, create it
            if (placedObject == null)
            {
                placedObject = Instantiate(
                    placementPrefab,
                    hitPose.position,
                    hitPose.rotation
                );

                // Its first target is the same place where it was created
                targetPosition = hitPose.position;
            }
            else
            {
                // If the object already exists, give it a new destination
                targetPosition = hitPose.position;
            }
        }
    }


}