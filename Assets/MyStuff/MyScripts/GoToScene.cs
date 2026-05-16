using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToScene : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Uses a string serialized field to go to scene of that name

	// Source used: https://discussions.unity.com/t/make-music-continue-playing-through-scenes/175434/2 

	[SerializeField]
	private string sceneToGoTo;

	[SerializeField]
	private int level; // Used in global tracker for restarting level from end scene

	public bool reload = false;
	// This is changeable for the case of target practice
	public string passFailText = "You escped!";

	private AudioSource source; // Audio source will be on camera rig
	private AudioClip clip;

	public bool successJingle = false;

	void Start()
	{
		source = FindFirstObjectByType<AudioSource>();
		clip = Resources.Load<AudioClip>("Success");
	}

	private void OnTriggerEnter(Collider col){
		if (col.CompareTag("Player")){
			// Play audio through scenes (play success jingle when level beaten)
			if (successJingle){
				GameObject dontDestroyAudio = new GameObject();
				AudioSource dontDestorySource = dontDestroyAudio.AddComponent<AudioSource>();
				dontDestorySource.clip = clip;
				dontDestorySource.PlayOneShot(clip);
				DontDestroyOnLoad(dontDestroyAudio);
			}

			if (!reload)
			{
				GlobalTracker.passFailText = passFailText;
				GlobalTracker.textColor = Color.green;
				GlobalTracker.levelSelected = level;
				SceneManager.LoadScene(sceneToGoTo);
			}
			else {
				SceneManager.LoadScene(GetStringFromReload());
			}
		}
	}

	private string GetStringFromReload(){
		// Gets string
		switch(GlobalTracker.levelSelected){
			case 0:
				return "Level Select";
			case 999:
				return "Tutorial";
			case 1000:
				return "Playground";
			case 1001:
				return "Target Practice";
			default:
				return "Level " + GlobalTracker.levelSelected;
		}
	}
}
