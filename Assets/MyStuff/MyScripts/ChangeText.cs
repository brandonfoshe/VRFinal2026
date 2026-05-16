using UnityEngine;
using TMPro;

public class ChangeText : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Updates main text box in Level End scene

	[SerializeField]
	private TextMeshProUGUI textBox;
	
	void Start(){
		textBox.color = GlobalTracker.textColor;
		textBox.text = GlobalTracker.passFailText;
	}
}
