using Unity.VisualScripting;
using UnityEngine;

public class RockRespawnZone : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Respawns rock at a certain point when they hit the death zone

	[SerializeField]
	private GameObject rockRespawn;

	void OnTriggerEnter(Collider col){
		if(col.CompareTag("Rock")){
			col.transform.position = rockRespawn.transform.position;
		}
		if(col.CompareTag("Player")){
			// Reset score when you leave game
			GlobalTracker.score = 0;
		}
	}
}
