using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;
using ETouch = UnityEngine.InputSystem.EnhancedTouch;

[RequireComponent(typeof(ARRaycastManager))]
public class RaycastPlacer : MonoBehaviour
{
    [SerializeField] GameObject placedPrefab;

    ARRaycastManager raycastManager;
    static readonly List<ARRaycastHit> hits = new();
    readonly List<GameObject> placed = new();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        ETouch.Touch.onFingerDown += OnFingerDown;
    }

    void OnDisable()
    {
        ETouch.Touch.onFingerDown -= OnFingerDown;
        EnhancedTouchSupport.Disable();
    }

    void OnFingerDown(ETouch.Finger finger)
    {
        if (finger.index != 0) return;
        if (placedPrefab == null) return;

        var screenPos = finger.currentTouch.screenPosition;
        if (raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon))
        {
            var pose = hits[0].pose;
            var go = Instantiate(placedPrefab, pose.position, pose.rotation);
            placed.Add(go);
        }
    }

    public void SetPlacedPrefab(GameObject prefab)
    {
        placedPrefab = prefab;
    }

    public void ClearAll()
    {
        foreach (var go in placed)
        {
            if (go != null) Destroy(go);
        }
        placed.Clear();
    }
}
