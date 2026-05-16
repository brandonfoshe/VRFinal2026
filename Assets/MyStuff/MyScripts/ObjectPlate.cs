using Oculus.Interaction.PoseDetection;
using UnityEngine;

public class ObjectPlate : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for Object pressure plate
	// Triggers when object is on plate, then false again when object is removed
	// Any object that can trigger is called a rock, has the "Rock" tag

	[SerializeField]
	private GameObject itemToTrigger, activator; // Activator is target with material, used to change target color


	[SerializeField]
	private Material activeMat, inactiveMat;

	private int counter = 0;

	private void OnTriggerEnter(Collider col){
		// When rock enters, increment counter
		if(col.CompareTag("Rock")){
			counter++;
			// First rock is put on
			if(counter == 1){
				itemToTrigger.SetActive(!itemToTrigger.activeSelf);
				activator.GetComponent<Renderer>().material = activeMat;
			}
		}
	}

	private void OnTriggerExit(Collider col){
		if(col.CompareTag("Rock")){
			counter--;
			// All rodks are taken off
			if(counter == 0){
				itemToTrigger.SetActive(!itemToTrigger.activeSelf);
				activator.GetComponent<Renderer>().material = inactiveMat;
			}
		}
	}
}
