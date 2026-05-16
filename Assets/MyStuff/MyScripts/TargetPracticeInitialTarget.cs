using UnityEngine;

public class TargetPracticeInitialTarget : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Just put on the initial target in target practice, since it's special

	// Source used: https://discussions.unity.com/t/calling-one-script-from-another-without-static-instance/159642/2

	TargetPracticeSpawnTarget spawnTarget;

	[SerializeField]
	private GameObject rules, score;

	public int numTargets = 3;

	void Start()
	{
		spawnTarget = FindFirstObjectByType<TargetPracticeSpawnTarget>();
	}

	void OnTriggerEnter(Collider col)
	{
		if (col.CompareTag("Rock"))
		{
			for(int i = 0; i < numTargets; i++){
				spawnTarget.SpawnTarget();
			}
			rules.SetActive(false);
			score.SetActive(true);
			Destroy(this.gameObject);
		}
	}
}
