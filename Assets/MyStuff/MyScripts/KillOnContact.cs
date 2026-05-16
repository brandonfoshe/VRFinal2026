using UnityEngine;
using UnityEngine.SceneManagement;

public class KillOnContact : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Takes player to a different scene, "Level End" by default, but can change for flexibillty

	[SerializeField]
	public string sceneToLoad = "Level End";

	private void OnTriggerEnter(Collider col){
		if (col.CompareTag("Player")){
			GlobalTracker.textColor = Color.red;
			GlobalTracker.passFailText = "You died!";
			// Player entered contact zone, they fail level
			SceneManager.LoadScene(sceneToLoad);
		}
	}
}
