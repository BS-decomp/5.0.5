using System;
using System.Collections;
using AppodealAds.Unity.Api;
using AppodealAds.Unity.Common;
using UnityEngine;

public class AdsManager : MonoBehaviour, IInterstitialAdListener, IRewardedVideoAdListener
{
	public static bool isBlockAds;

	public static bool isShow;

	private static Action<int, string> RewardedVideoComplete;

	private static Action RewardedVideoFailed;

	private static Action RewardedVideoAborted;

	private static int TimerID;

	private static int FinishRewardedVideo = -1;

	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Init();
	}

	// BS505: ad SDK removed; no javaclass, no callbacks.
	private static readonly bool AdSdkPresent = false;

	private void Init()
	{
		if (!AdSdkPresent)
		{
			try
			{
				UnityEngine.Debug.Log("[BS505] AdsManager disabled (no ad SDK)");
			}
			catch (System.Exception ex)
			{
				UnityEngine.Debug.LogWarning("[BS505] AdsManager log failed: " + ex.Message);
			}
			return;
		}
		Appodeal.disableNetwork("avocarrot");
		Appodeal.disableNetwork("facebook");
		Appodeal.disableNetwork("flurry");
		Appodeal.disableNetwork("pubnative");
		Appodeal.disableNetwork("yandex");
		Appodeal.disableNetwork("startapp");
		UserSettings userSettings = new UserSettings();
		if (!CryptoPrefs.HasKey("Age"))
		{
			CryptoPrefs.SetInt("Age", UnityEngine.Random.Range(12, 18));
		}
		userSettings.setAge(CryptoPrefs.GetInt("Age"));
		Appodeal.muteVideosIfCallsMuted(true);
		Appodeal.setRewardedVideoCallbacks(this);
		Appodeal.setInterstitialCallbacks(this);
		Appodeal.initialize("fd12215587d2499bf80048b3ef940e61a2f341760ce6d1b4", 131);
	}

	private IEnumerator CheckHostsFile()
	{
		WWW www = new WWW("file:///etc/hosts");
		yield return www;
		if (www.error == string.Empty && www.size > 100)
		{
			isBlockAds = true;
		}
	}

	public static void ShowAny()
	{
		ShowAny("default");
	}

	public static void ShowAny(string placement)
	{
		// BS505: no ad SDK -> nothing to show.
		if (!AdSdkPresent)
		{
			return;
		}
		if (Appodeal.isLoaded(3))
		{
			isShow = true;
			Appodeal.show(3, placement);
		}
		else if (Appodeal.isLoaded(128))
		{
			isShow = true;
			Appodeal.show(128, placement);
		}
	}

	public static void ShowInterstitial()
	{
		ShowInterstitial("default");
	}

	public static void ShowInterstitial(string placement)
	{
		// BS505: no ad SDK -> nothing to show.
		if (!AdSdkPresent)
		{
			return;
		}
		if (Appodeal.isLoaded(3))
		{
			isShow = true;
			Appodeal.show(3, placement);
		}
	}

	public static void ShowRewardedVideo(Action<int, string> complete, Action failed, Action aborted)
	{
		ShowRewardedVideo(complete, failed, aborted, "default");
	}

	public static void ShowRewardedVideo(Action<int, string> complete, Action failed, Action aborted, string placement)
	{
		RewardedVideoComplete = complete;
		RewardedVideoFailed = failed;
		RewardedVideoAborted = aborted;
		FinishRewardedVideo = -1;
		// BS505: no ad SDK. Report "not available" through the same path as an empty
		// inventory, so the UI unblocks and the player gets no reward.
		if (!AdSdkPresent)
		{
			RewardedVideoFinished(2);
			return;
		}
		if (Appodeal.isLoaded(128))
		{
			isShow = true;
			Appodeal.show(128, placement);
		}
		else
		{
			RewardedVideoFinished(2);
		}
	}

	private static void RewardedVideoFinished(int isComplete)
	{
		RewardedVideoFinished(isComplete, 0, string.Empty);
	}

	private static void RewardedVideoFinished(int isComplete, int amount, string name)
	{
		if (FinishRewardedVideo != 0)
		{
			FinishRewardedVideo = isComplete;
		}
		if (TimerManager.IsActive(TimerID))
		{
			return;
		}
		TimerID = TimerManager.In(0.2f, () =>
		{
			if (isComplete == 0)
			{
				if (RewardedVideoComplete != null)
				{
					RewardedVideoComplete(amount, name);
				}
			}
			else if (isComplete == 1)
			{
				if (RewardedVideoAborted != null)
				{
					RewardedVideoAborted();
				}
			}
			else if (RewardedVideoFailed != null)
			{
				RewardedVideoFailed();
			}
			RewardedVideoComplete = null;
			RewardedVideoFailed = null;
			RewardedVideoAborted = null;
		});
	}

	private void Print(string text)
	{
		if (Settings.Console)
		{
			TimerManager.In(0.1f, () =>
			{
				MonoBehaviour.print(text);
			});
		}
	}

	public void onRewardedVideoLoaded()
	{
		Print("Rewarded Video loaded");
	}

	public void onRewardedVideoFailedToLoad()
	{
		RewardedVideoFinished(1);
		Print("Rewarded Video failed");
	}

	public void onRewardedVideoShown()
	{
		Print("Rewarded Video shown");
	}

	public void onRewardedVideoClosed(bool isFinished)
	{
		Print("Rewarded Video closed");
		isShow = false;
	}

	public void onRewardedVideoFinished(int amount, string name)
	{
		RewardedVideoFinished(0);
		Print("Rewarded Video finished");
		isShow = false;
	}

	public void onInterstitialLoaded(bool isPrecache)
	{
		Print("Interstitial loaded");
	}

	public void onInterstitialFailedToLoad()
	{
		Print("Interstitial failed");
	}

	public void onInterstitialShown()
	{
		Print("Interstitial opened");
	}

	public void onInterstitialClosed()
	{
		Print("Interstitial closed");
		isShow = false;
	}

	public void onInterstitialClicked()
	{
		Print("Interstitial clicked");
		isShow = false;
	}
}
