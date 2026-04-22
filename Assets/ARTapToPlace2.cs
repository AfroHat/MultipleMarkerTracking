using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTapToPlace2 : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public Vector3 placementOffset = new Vector3(0, 0.02f, 0);

    private ARRaycastManager raycastManager;
    static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            Vector3 spawnPosition = hitPose.position + placementOffset;
            Quaternion spawnRotation = Quaternion.Euler(0, hitPose.rotation.eulerAngles.y, 0);

            Instantiate(prefabToSpawn, spawnPosition, spawnRotation);
        }
    }
}