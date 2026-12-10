using UnityEngine;

// BS505: boot scene (AwakeScene) gate. The original Start() ran an XLua script that read
// classes.dex and Assembly-CSharp.dll out of the APK, hashed their sizes and used that MD5
// as the RC4 key for every scene name (LevelManager.LoadLevel). XLua and the native
// libraries are gone, so the key is a constant now and the scene is loaded directly.
// The value below is MD5("7912180" + "2176032" + "fuckyouruit") - the dex and dll sizes of
// the original 5.0.5 APK. It decides all 72 scene names: do not change it.
public class Helloworld : MonoBehaviour
{
	public const string SceneKey = "4a75f550ef197657d252e2957e2395af";

	// Kept: serialized in Assets/Levels/tkfg7ti6jozMcw==.unity, removing it would edit the scene.
	public CryptoString text;

	private void Awake()
	{
		// Set before any Start(): LevelManager divides by the key length.
		Utils.test = SceneKey;
		Debug.Log("[BS505] scene key fixed");
	}

	private void Start()
	{
		try
		{
			Debug.Log("[BS505] loading scene: Logo");
			LevelManager.LoadLevel("Logo");
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[BS505] cannot load Logo: " + ex);
		}
	}
}
