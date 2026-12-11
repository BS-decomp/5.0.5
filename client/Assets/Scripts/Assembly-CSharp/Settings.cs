using UnityEngine;

public class Settings
{
	public static int Font;

	public static bool FPSMeter;

	public static bool Console;

	public static bool Chat = true;

	public static bool ShowDamage;

	public static bool BulletHole = true;

	public static bool Blood = true;

	public static bool HitMarker = true;

	public static int ColorCrosshair;

	public static float RenderDistance = 0.2f;

	public static float Sensitivity = 0.2f;

	public static float Volume = 0.8f;

	public static bool Sound = true;

	public static bool AmbientSound = true;

	public static bool Lefty;

	public static float ButtonAlpha = 1f;

	public static bool HUD = true;

	public static bool ShowWeapon = true;

	public static bool Shell = true;

	public static bool ProjectileEffect = true;

	public static bool SmokePlume = true;

	public static void Load()
	{
		Font = GetInt("Font", 0);
		FPSMeter = GetBool("FPSMeter", false);
		Console = true; // BS505: diagnostics - in-game console must be on from the first frame
		Chat = GetBool("Chat", true);
		ShowDamage = GetBool("ShowDamage", false);
		BulletHole = GetBool("BulletHole", true);
		Blood = GetBool("Blood", true);
		HitMarker = GetBool("HitMarker", true);
		ColorCrosshair = GetInt("ColorCrosshair", 0);
		RenderDistance = GetFloat("RenderDistance", 0.2f);
		Sensitivity = GetFloat("Sensitivity", 0.2f);
		Volume = GetFloat("Volume", 0.8f);
		Sound = GetBool("Sound", true);
		AmbientSound = GetBool("AmbientSound", true);
		Lefty = GetBool("Lefty", false);
		ButtonAlpha = Mathf.Clamp(GetFloat("ButtonAlpha", 1f), 0.01f, 1f);
		HUD = GetBool("HUD", true);
		ShowWeapon = GetBool("ShowWeapon", true);
		Shell = GetBool("Shell", true);
		ProjectileEffect = GetBool("ProjectileEffect", true);
		SmokePlume = GetBool("SmokePlume", true);
		AudioListener.volume = Volume;
	}

	public static void Save()
	{
		SetInt("Font", Font);
		SetBool("FPSMeter", FPSMeter);
		SetBool("Console", Console);
		SetBool("Chat", Chat);
		SetBool("ShowDamage", ShowDamage);
		SetBool("BulletHole", BulletHole);
		SetBool("Blood", Blood);
		SetBool("HitMarker", HitMarker);
		SetInt("ColorCrosshair", ColorCrosshair);
		SetFloat("RenderDistance", RenderDistance);
		SetFloat("Sensitivity", Sensitivity);
		SetFloat("Volume", Volume);
		SetBool("Sound", Sound);
		SetBool("AmbientSound", AmbientSound);
		SetBool("Lefty", Lefty);
		SetFloat("ButtonAlpha", Mathf.Clamp(ButtonAlpha, 0.01f, 1f));
		SetBool("HUD", HUD);
		SetBool("ShowWeapon", ShowWeapon);
		SetBool("Shell", Shell);
		SetBool("ProjectileEffect", ProjectileEffect);
		SetBool("SmokePlume", SmokePlume);
		AudioListener.volume = Volume;
	}

	private static bool GetBool(string key, bool defaultValue)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetInt(key) == 1;
		}
		return defaultValue;
	}

	private static int GetInt(string key, int defaultValue)
	{
		return PlayerPrefs.GetInt(key, defaultValue);
	}

	private static float GetFloat(string key, float defaultValue)
	{
		return PlayerPrefs.GetFloat(key, defaultValue);
	}

	private static void SetBool(string key, bool value)
	{
		PlayerPrefs.SetInt(key, value ? 1 : 0);
	}

	private static void SetInt(string key, int value)
	{
		PlayerPrefs.SetInt(key, value);
	}

	private static void SetFloat(string key, float value)
	{
		PlayerPrefs.SetFloat(key, value);
	}
}
