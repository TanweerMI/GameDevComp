using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManagerForPlacement : MonoBehaviour {

    [SerializeField]
    Camera sceneCamera;

    Vector3 lastPosition;

    [SerializeField]
    LayerMask placementLayerMask;

    public GameObject objectToPlace;
    public string tagObjectToPlace;

    public int placedCount = 0;

    public Vector3 getSelectedMapPos() {
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPosition = sceneCamera.ScreenToWorldPoint(mousePos);
        worldPosition.z = 0; 

        RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero, 0, placementLayerMask);

        if (hit.collider != null) {
            lastPosition = hit.point;
        }
        else {
            lastPosition = worldPosition; // If nothing was hit, return the world position
        }

        return lastPosition;
    }

    // Update is called once per frame
    void Update() {
        if (Input.GetMouseButtonDown(0)) { // 0 is the left mouse button
            Vector3 placePosition = getSelectedMapPos();
            // Instantiate the object at the calculated position
            Instantiate(objectToPlace, placePosition, Quaternion.identity);

            placedCount++;
        }

        else if (Input.GetMouseButtonDown(1)) // Right mouse button
        {
            Vector3 worldPosition = getSelectedMapPos();
            RaycastHit2D hit = Physics2D.Raycast(worldPosition, -Vector2.up, Mathf.Infinity, placementLayerMask);
            if (hit.collider != null && hit.collider.CompareTag(tagObjectToPlace)) {
                Destroy(hit.collider.gameObject);

                placedCount--;
            }
        }
    }
}

