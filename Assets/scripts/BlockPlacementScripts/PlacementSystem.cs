using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{

    public GameObject mouseIndicator;
	public GameObject cellIndicator;

	public Grid grid;

    public InputManagerForPlacement inputManager;

	private void Start() {
		if (inputManager == null) {
			inputManager = FindObjectOfType<InputManagerForPlacement>();
		}
	}

	// Update is called once per frame
	void Update() {
        Vector3 mousePosition = inputManager.getSelectedMapPos();
		mousePosition.z = mouseIndicator.transform.position.z;
		Vector3Int gridPosition = grid.WorldToCell(mousePosition);

		mouseIndicator.transform.position = mousePosition;
		cellIndicator.transform.position = grid.CellToWorld(gridPosition);


    }
}
