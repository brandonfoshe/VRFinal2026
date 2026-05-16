using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TimeController : MonoBehaviour
{

	// Script by Brandon Foshe, derived from Youtube Tutorial
	// Adapted from ZenGarden day/night TimeController
	// Time multiplier needs to be set super high quick changes - 15,000 default changes every couple of seconds
	// Make sure to start it on the state that GREEN will indicate

	[SerializeField]
	private float timeMultiplier, startHour, sunriseHour, sunsetHour;

	[SerializeField]
	GameObject itemToTrigger, lightBase; // Light base is the colored material section near the light

	[SerializeField]
	private Light doorLight;

	[SerializeField]
	private Material activeMat, inactiveMat;

	private DateTime currentTime;
	private TimeSpan sunriseTime, sunsetTime;

	private bool dayCheck = true;
	private bool switchDay = true;
	private bool switchLight = true;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		currentTime = DateTime.Now.Date + TimeSpan.FromHours(startHour);

		sunriseTime = TimeSpan.FromHours(sunriseHour);
		sunsetTime = TimeSpan.FromHours(sunsetHour);
	}

	// Update is called once per frame
	void Update()
	{
		UpdateTimeOfDay();
	}

	private void UpdateTimeOfDay()
	{
		currentTime = currentTime.AddSeconds(timeMultiplier * Time.deltaTime);

		dayCheck = currentTime.TimeOfDay >= sunriseTime && currentTime.TimeOfDay <= sunsetTime;

		if(dayCheck != switchDay){
			itemToTrigger.SetActive(!itemToTrigger.activeSelf);
			switchDay = dayCheck;

			// Change light color
			switchLight = !switchLight;

			if(switchLight){
				// Active state
				doorLight.color = Color.green;
				lightBase.GetComponent<Renderer>().material = activeMat;
			}
			else{
				// Inactive state
				doorLight.color = Color.red;
				lightBase.GetComponent<Renderer>().material = inactiveMat;
			}
		}
	}
}
