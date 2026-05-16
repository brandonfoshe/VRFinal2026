using UnityEngine;

public class Plate : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for pressure plate (single activation)

	[SerializeField]
	private Material activatedMat;
	[SerializeField]
	private GameObject itemToTrigger;

	private bool activated = false;

	private void OnTriggerEnter(Collider col)
	{
		// Check to see if it was activated already, if not, also check if the collider is the player
		if (!activated && col.CompareTag("Player"))
		{
			activated = true;
			this.GetComponent<Renderer>().material = activatedMat;
			// Trigger
			itemToTrigger.SetActive(!itemToTrigger.activeSelf);
		}
	}
}
