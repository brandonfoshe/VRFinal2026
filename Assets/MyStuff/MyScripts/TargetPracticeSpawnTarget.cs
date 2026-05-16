using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class TargetPracticeSpawnTarget : MonoBehaviour
{

    // Script written by Brandon Foshe
    // Spawns a new target in a random zone

    public List<GameObject> spawnTrackers = new List<GameObject>();

    private int section, randomX, randomY, randomZ;
    private Vector3 initial, updated;

    public GameObject targetPrefab, player;

    public void SpawnTarget(){
        // Choose a random section from the list (4 quadrants) and spits it out a semi random spot
		section = Random.Range(0, spawnTrackers.Count);
        initial = spawnTrackers[section].transform.position;
        randomY  = Random.Range(-2, 2);
        // Since my area is a rectangle, switch X and Z if I get one of the sections to the side (section 3 or 4)
        if(section == 0 || section == 1){
			randomX = Random.Range(-5, 5);
			randomZ = Random.Range(-2, 2);
		}
        else
        {
			randomX = Random.Range(-2, 2);
			randomZ = Random.Range(-5, 5);
		}
		updated = new Vector3(initial.x + randomX, initial.y + randomY, initial.z + randomZ);

		GameObject newTarget = Instantiate(targetPrefab);
        newTarget.transform.position = updated;
        newTarget.transform.LookAt(player.transform);
        newTarget.transform.Rotate(-90, 0, 0);
	}
}
