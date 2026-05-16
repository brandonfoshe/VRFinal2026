using UnityEngine;

public class Key : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for Key components
	/** Instructions:
	 * Attach this script to the key trigger zone
	 * On the actual key, attach colorKey tag to it
	 */

	// Source: https://discussions.unity.com/t/load-audio-files-with-resources-load-and-play-them/50403/6

	[SerializeField]
	private KeyColor color;
	[SerializeField]
	private GameObject itemToTrigger;

	private AudioSource source; // Audio source will be on camera rig
	private AudioClip clip;

	void Start(){
		source = FindFirstObjectByType<AudioSource>();
		clip = Resources.Load<AudioClip>("Key");
	}

	public enum KeyColor
	{
		Green,
		Blue,
		Yellow,
		Red
	}

	private void OnTriggerEnter(Collider col)
	{
		// Basically the same as wire logic, which I did first, except that it destroys the key (prevents respawning too)
		string keyColorTag = (string)(color + "Key");
		if (col.CompareTag(keyColorTag))
		{
			itemToTrigger.SetActive(!itemToTrigger.activeSelf);
			source.PlayOneShot(clip);
			Destroy(col.gameObject);
			Destroy(this.gameObject);
		}
	}
}
