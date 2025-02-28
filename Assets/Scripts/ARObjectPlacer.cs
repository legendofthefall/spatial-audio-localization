using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ARObjectPlacer : MonoBehaviour
{
    public GameObject soundPrefab; // Assign this in the Inspector
    private ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                // Check if the touch hits an existing object
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                RaycastHit hit;
                
                if (Physics.Raycast(ray, out hit))
                {
                    // If the hit object is a placed AR object, destroy it
                    if (hit.collider.gameObject.CompareTag("SoundObject"))
                    {
                        Destroy(hit.collider.gameObject);
                        Debug.Log("🗑️ AR Object Deleted!");
                        return;
                    }
                }

                // If no object is tapped, place a new one
                if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                {
                    Pose hitPose = hits[0].pose;

                    // Ensure the object is placed slightly above the ground
                    hitPose.position.y += 0.05f;

                    GameObject placedObject = Instantiate(soundPrefab, hitPose.position, hitPose.rotation);
                    placedObject.tag = "SoundObject"; // Assign a tag to allow deletion
                }
            }
        }
    }
}
