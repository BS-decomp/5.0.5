using Beebyte.Obfuscator;
using UnityEngine;

public class mAboutGame : MonoBehaviour
{
	[SkipRename]
	public void Vkontakte()
	{
		Application.OpenURL("https://vk.com/rexetstudio");
	}

	[SkipRename]
	public void Facebook()
	{
		Application.OpenURL("https://www.facebook.com/Block-Strike-1493507804286160/");
	}

	[SkipRename]
	public void Twitter()
	{
		Application.OpenURL("https://twitter.com/RexetStudio");
	}

	[SkipRename]
	public void Share()
	{
		AndroidNativeFunctions.ShareText(Localization.Get("ShareText") + "https://play.google.com/store/apps/details?id=com.rexetstudio.blockstrike", "Block Strike", Localization.Get("Share"));
	}

	[SkipRename]
	public void PrivacyPolicy()
	{
		if (Localization.language == "Russia")
		{
			Application.OpenURL("http://blockstrike.org/ru/policy");
		}
		else
		{
			Application.OpenURL("http://blockstrike.org/en/policy");
		}
	}
}
