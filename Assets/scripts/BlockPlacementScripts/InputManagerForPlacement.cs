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
    public CondenserInteraction condenser;

    public Grid grid; //same grid in placement system script

    private void Start()
    {
        sceneCamera = Camera.main;
    }

    /*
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
    */

    public Vector3 getSelectedMapPos() {
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPosition = sceneCamera.ScreenToWorldPoint(mousePos);
        worldPosition.z = 0;

        RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero, 0, placementLayerMask);

        if (hit.collider != null) {
            lastPosition = hit.collider.gameObject.transform.position; // Use the position of the hit grid cell
        }
        else {
            Vector3Int cellPosition = grid.WorldToCell(worldPosition);
            lastPosition = grid.GetCellCenterWorld(cellPosition); // If nothing was hit, use the grid cell center


        }

        return lastPosition;

}

    // Update is called once per frame
    void Update() {
        condenser = FindObjectOfType<CondenserInteraction>();

        if (Input.GetMouseButtonDown(0) && condenser.isPlacingObject) { // 0 is the left mouse button
            Vector3 placePosition = getSelectedMapPos();
            // Instantiate the object at the calculated position
            GameObject instanciatedObject = Instantiate(objectToPlace, placePosition, Quaternion.identity);
            instanciatedObject.gameObject.tag = "Placed";
            condenser.onPlacing();
        }
    }
}

