using UnityEngine;

public class PlayerRetrigger : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for multi-activate button

	[SerializeField]
	private Material activatedMat, deactivatedMat;
	[SerializeField]
	private GameObject itemToTrigger, activator; // Activator is target w/ material, used to change target color

	public bool colorSwitch = true;
	// If object starts DISABLED, set to false in inspector

	public void OnPush()
	{
		colorSwitch = !colorSwitch;
		// Switch to the color it's not
		if(colorSwitch){
			activator.GetComponent<Renderer>().material = activatedMat;
		}
		if(!colorSwitch){
			activator.GetComponent<Renderer>().material = deactivatedMat;
		}

		// Then switch item state, allows retriggers
		itemToTrigger.SetActive(!itemToTrigger.activeSelf);
	}
}
