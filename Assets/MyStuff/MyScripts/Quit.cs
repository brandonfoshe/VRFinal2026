using UnityEngine;

public class Quit : MonoBehaviour
{
	// Script written by Brandon Foshe
	// (It's a very original script, I know)

	private void OnTriggerEnter(Collider col)
	{
		if (col.CompareTag("Player"))
		{
			Debug.Log("App quit");
			Application.Quit();
		}
	}
}
