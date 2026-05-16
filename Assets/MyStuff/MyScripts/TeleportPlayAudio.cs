using UnityEngine;

public class TeleportPlayAudio : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Plays audio on teleportation
	// Attached to TP prefabs, when detects players assume teleported
	// This is probably not how I should be doing it

	private AudioSource source; // Audio source will be on camera rig
	private AudioClip clip;

	void Start()
	{
		source = FindFirstObjectByType<AudioSource>();
		clip = Resources.Load<AudioClip>("Teleport");
	}

	private void OnTriggerEnter(Collider col){
		if(col.CompareTag("Player")){
			// Detected player, play audio
			source.PlayOneShot(clip);
		}
	}
}
