using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTapToPlace : MonoBehaviour
{
    public GameObject prefabToSpawn;

    private ARRaycastManager raycastManager;
    private GameObject spawnedObject;

    static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        // Only handle one touch
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        // Only act when touch begins
        if (touch.phase != TouchPhase.Began)
            return;

        // Raycast against detected planes
        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (spawnedObject == null)
            {
                // Spawn object
                spawnedObject = Instantiate(prefabToSpawn, hitPose.position, hitPose.rotation);
            }
            else
            {
                // Move existing object
                spawnedObject.transform.position = hitPose.position;
                spawnedObject.transform.rotation = hitPose.rotation;
            }
        }
    }
}