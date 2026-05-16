using UnityEngine;

public class Wire : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for Wire components
	/** Instructions:
	 * Attach this script to the wire trigger zone
	 * On the physical wire portion, attach tag with color wire on it
	 */

	[SerializeField]
	private WireColor color;
	[SerializeField]
	private GameObject itemToTrigger;

	 public enum WireColor
	 {
		Green,
		Blue,
		Yellow,
		Red
	 }

	private AudioSource source; // Audio source will be on camera rig
	private AudioClip clip;

	void Start()
	{
		source = FindFirstObjectByType<AudioSource>();
		clip = Resources.Load<AudioClip>("Zap");
	}

	private void OnTriggerEnter(Collider col)
	{
		// Makes wireColorTag a string that's set to the color enum, plus the Wire word
		// Correlates to the tags I have availabe for the possible wire colors
		// Ensures a red wire part cannot trigger a yellow wire trigger, but can trigger multiple red wire triggers
		string wireColorTag = (string)(color + "Wire");
		if (col.CompareTag(wireColorTag))
		{
			source.PlayOneShot(clip);
			// Wire is the right color, so it triggers
			// enables it if it started disabled, disables if it started enabled
			itemToTrigger.SetActive(!itemToTrigger.activeSelf);
		}
	}

	private void OnTriggerExit(Collider col)
	{
		string wireColorTag = (string)(color + "Wire");
		if (col.CompareTag(wireColorTag))
		{
			itemToTrigger.SetActive(!itemToTrigger.activeSelf);
		}
	}
}
