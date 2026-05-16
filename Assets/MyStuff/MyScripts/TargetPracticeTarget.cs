using UnityEngine;

public class TargetPracticeTarget : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Special targets used in target practice

	// Source used: https://discussions.unity.com/t/calling-one-script-from-another-without-static-instance/159642/2

	TargetPracticeSpawnTarget spawnTarget;

	private AudioSource source; // Audio source will be on camera rig
	private AudioClip clip;

	void Start(){
		spawnTarget = FindFirstObjectByType<TargetPracticeSpawnTarget>();
		source = FindFirstObjectByType<AudioSource>();
		clip = Resources.Load<AudioClip>("Ding");
	}

	void OnTriggerEnter(Collider col){
		if(col.CompareTag("Rock")){
			source.PlayOneShot(clip);
			GlobalTracker.score++;
			spawnTarget.SpawnTarget();
			Destroy(this.gameObject);
		}
	}
}
