using Newtonsoft.Json.Bson;
using Unity.VisualScripting;
using UnityEngine;

public class RespawnItem : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Instead of destroying and respawning the item (which causes problems)
	// Moves original item to a new location - moveLocation

	[SerializeField]
	private GameObject itemToMove, moveLocation;

	private Rigidbody rb;

	void Start(){
		rb = itemToMove.GetComponent<Rigidbody>();
	}

	public void OnButtonPress(){
		if(itemToMove == null){
			// In an attempt to stop it from breaking once it hits a null key
			return;
		}
		// Stop momentum if falling (problem where keys couldn't respawn if they were falling too fast)
		rb.isKinematic = !rb.isKinematic;
		// Move original item to move location
		itemToMove.transform.position = moveLocation.transform.position;
		// Resume normal movement
		rb.isKinematic = !rb.isKinematic;
		// Maybe play an explosion sound?
		// Add later
	}
}
