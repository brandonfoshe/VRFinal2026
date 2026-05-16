using UnityEngine;

public class EnemyBound : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Contains the enemy to not "see" the player if they aren't in the danger zone
	// Attach to invisible collider gameObject that does not move and make trigger zone

	// Only reference to a single enemy, not ALL enemies
	[SerializeField]
	private Enemy enemy;

	private AudioSource source; // Audio source will be on camera rig
	private AudioClip clip;

	void Start()
	{
		source = FindFirstObjectByType<AudioSource>();
		clip = Resources.Load<AudioClip>("Ghost");
	}

	// When player enters danger zone, activate enemy movement
	private void OnTriggerEnter(Collider col){
		if(col.CompareTag("Player")){
			source.PlayOneShot(clip);
			enemy.enemyCanMove = true;
		}
	}

	private void OnTriggerExit(Collider col){
		if(col.CompareTag("Player")){
			source.Stop();
			enemy.enemyCanMove = false;
		}
	}
}
