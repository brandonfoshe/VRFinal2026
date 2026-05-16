//using NUnit.Framework;
//using UnityEngine;
//using System.Collections.Generic;

//public class ResetField : MonoBehaviour
//{

//	// Script written by Brandon Foshe
//	// Resets an area by Destroying the components (if not already) and reinstantiating them

//	public List<GameObject> itemsToReplace = new List<GameObject>();

//	public List<Transform> spawnLocations = new List<Transform>();

//	public List<GameObject> itemsToSpawn = new List<GameObject>();

//	public void OnButtonPress(){
//		for(int i = 0; i < itemsToReplace.Count; i++){
//			// Destroy item before replacing
//			Destroy(itemsToReplace[i]);
//			// Replace with new Item at its original set spawn location
//			itemsToReplace[i] = Instantiate(itemsToSpawn[i], spawnLocations[i]);
//		}
//	}

//	// TEST CASE FOR EDITOR TESTING
//	private void OnTriggerEnter(Collider col)
//	{
//		if (col.CompareTag("Main"))
//		{
//			//Trigger like a button press when player enters col zone
//			OnButtonPress();
//		}
//	}
//}
