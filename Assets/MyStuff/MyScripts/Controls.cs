using UnityEngine;

public class Controls : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Ensure controls are only shown first time you enter game

	[SerializeField]
	private GameObject player;
	// Set to be the camera rig. Ensures that the player doesn't spawn facing the wall after the first time

	void Start(){
		if(GlobalTracker.showControls){
			GlobalTracker.showControls = false;
		}
		else {
			// Sets the camera to face away from the wall
			player.transform.Rotate(0, 180, 0);
			this.gameObject.SetActive(false);
		}
	}
}
