
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PortalSpawner : MonoBehaviour
{
    [Header("Portal")]
    public GameObject portalPrefab;
    public float surfaceOffset = 0.01f;

    private ARRaycastManager raycastManager;
    private ARPlaneManager planeManager;
    private Camera arCamera;

    private GameObject spawnedPortal;

    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private int previousPlaneCount = -1;

    void Start()
    {
        raycastManager = FindAnyObjectByType<ARRaycastManager>();
        planeManager = FindAnyObjectByType<ARPlaneManager>();
        arCamera = Camera.main;

        Debug.Log("=== PORTAL SPAWNER STARTED ===");

        Debug.Log("Raycast Manager: " + (raycastManager != null));
        Debug.Log("Plane Manager: " + (planeManager != null));
        Debug.Log("AR Camera: " + (arCamera != null));
        Debug.Log("Portal Prefab: " + (portalPrefab != null));
    }

    void Update()
    {
        if (planeManager != null)
        {
            int count = planeManager.trackables.count;

            if (count != previousPlaneCount)
            {
                previousPlaneCount = count;
                Debug.Log("Detected planes: " + count);
            }
        }

        // Mobile touch
        if (Input.touchCount > 0 &&
            Input.GetTouch(0).phase == TouchPhase.Began)
        {
            TrySpawn(Input.GetTouch(0).position);
        }

        // Editor mouse testing
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            TrySpawn(Input.mousePosition);
        }
#endif
    }

    void TrySpawn(Vector2 screenPosition)
    {
        if (raycastManager == null || planeManager == null ||
            arCamera == null || portalPrefab == null)
        {
            Debug.LogError("Missing references!");
            return;
        }

        Debug.Log("Screen tap: " + screenPosition);

        // Get all detected plane hits at the finger position
        if (!raycastManager.Raycast(
            screenPosition,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Debug.Log("No plane hit at finger position.");
            return;
        }

        ARRaycastHit? selectedHit = null;

        // Find a vertical plane rather than blindly using hits[0]
        foreach (ARRaycastHit hit in hits)
        {
            ARPlane plane = hit.trackable as ARPlane;

            if (plane != null &&
                plane.alignment == PlaneAlignment.Vertical)
            {
                selectedHit = hit;
                break;
            }
        }

        if (!selectedHit.HasValue)
        {
            Debug.Log("No vertical wall found at this tap.");
            return;
        }

        ARRaycastHit wallHit = selectedHit.Value;

        // Use the actual raycast world position
        Vector3 position = wallHit.pose.position;

        // Get the wall's surface normal
        Vector3 wallNormal = wallHit.pose.up;

        // Make the portal face the camera
        if (Vector3.Dot(
            wallNormal,
            arCamera.transform.position - position) < 0)
        {
            wallNormal = -wallNormal;
        }

        Quaternion rotation = Quaternion.LookRotation(
            wallNormal,
            Vector3.up
        );

        // Small offset away from the wall
        position += wallNormal * surfaceOffset;

        if (spawnedPortal != null)
        {
            Destroy(spawnedPortal);
        }

        spawnedPortal = Instantiate(
            portalPrefab,
            position,
            rotation
        );

        Debug.Log("Wall hit position: " + position);
        Debug.Log("Portal actual position: " +
                  spawnedPortal.transform.position);
        Debug.Log("PORTAL PLACED ON WALL!");
    }
}
