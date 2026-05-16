using UnityEngine;
using TMPro;

public class TargetPracticeScore : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Updates score text for target practice

	[SerializeField]
	private TextMeshProUGUI textBox;

	void Update(){
		if (GlobalTracker.score >= 10)
		{
			textBox.color = Color.green;
			textBox.text = ("You win!!\n\n(Score resets when leaving)\nScore: " + GlobalTracker.score);
		}
		else { 
			textBox.color = Color.white;
			textBox.text = ("(Score resets when leaving)\nScore: " + GlobalTracker.score); 
		}
	}
}
