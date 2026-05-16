using UnityEngine;

public class Button : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for button (single press, then activate)

	[SerializeField]
	private Material activatedMat;
	[SerializeField]
	private GameObject itemToTrigger;

	private bool activated = false;
	private Renderer renderer;

	void Start(){
		renderer = this.gameObject.GetComponent<Renderer>();
	}

	public void OnPush(){
		// Check to see if it was ativated yet
		if(!activated){
			activated = true;
			renderer.material = activatedMat;
			// Trigger
			itemToTrigger.SetActive(!itemToTrigger.activeSelf);
		}
	}
}
