using Unity.VisualScripting;
using UnityEngine;

public class Target : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for activatable target (triggers forever once item hits it)

	[SerializeField]
	private GameObject itemToTrigger, activator; // Activator is target with material, used to change target color

	[SerializeField]
	private Material activeMat, inactiveMat;

	private bool active = false;

	private AudioSource source; // Audio source will be on camera rig
	private AudioClip clip;

	void Start()
	{
		source = FindFirstObjectByType<AudioSource>();
		clip = Resources.Load<AudioClip>("Ding");
	}

	private void OnTriggerEnter(Collider col){
		if(col.CompareTag("Rock")){
			source.PlayOneShot(clip);
			itemToTrigger.SetActive(!itemToTrigger.activeSelf);
			active = !active;
			if(active){
				activator.GetComponent<Renderer>().material = activeMat;
			}
			else{
				activator.GetComponent<Renderer>().material = inactiveMat;
			}
		}
	}
}
