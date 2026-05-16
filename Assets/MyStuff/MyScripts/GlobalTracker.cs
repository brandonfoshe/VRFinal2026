using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public static class GlobalTracker
{

	// Script written by Brandon Foshe
	// Tracks global variables that persist through scene changes

	// used to track level selected when restarting levels
	public static int levelSelected;

	// Used to keep light state for time door
	public static int currentLight = 0;

	// Used for pass / fail text in level end
	public static Color textColor;
	public static string passFailText;

	// Make sure controls only show once
	public static bool showControls = true;

	// Used in Target practice
	public static int score = 0;
}
