using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{

	// Script written by Brandon Foshe
	// Logic for enemy chasing
	// Source used: https://discussions.unity.com/t/how-to-make-enemy-chase-player-basic-ai/45275/6

	[SerializeField]
	private float speed;

	public Transform player;
	public bool enemyCanMove = false;

	void Update(){
		if (enemyCanMove){

			transform.LookAt(player);
			transform.position += transform.forward * speed * Time.deltaTime;
		}
	}
}
