using Beebyte.Obfuscator;
using UnityEngine;

public class mInAppManager : MonoBehaviour
{
	private GameCurrency Currency;

	private bool isRewardedVideo;

	[SkipRename]
	public void OnRewardedVideo(int currency)
	{
		if (!AccountManager.isConnect)
		{
			UIToast.Show(Localization.Get("Connection account"));
		}
		else
		{
			if (isRewardedVideo)
			{
				return;
			}
			Currency = (GameCurrency)currency;
			if (Currency != GameCurrency.Gold || AccountManager.GetGold() < 8000)
			{
				UIToast.Show(Localization.Get("Please wait") + "...");
				isRewardedVideo = true;
				TimerManager.In(0.5f, () =>
				{
					AdsManager.ShowRewardedVideo(RewardedVideoComplete, RewardedVideoFailed, RewardedVideoAborted, (Currency != GameCurrency.Gold) ? "RewardedMoney" : "RewardedGold");
				});
			}
		}
	}

	private void RewardedVideoComplete(int amount, string name)
	{
		TimerManager.In(0.3f, () =>
		{
			if (Currency == GameCurrency.Money)
			{
				UIToast.Show("+50 " + Localization.Get("Money"));
			}
			else
			{
				AccountManager.Rewarded(() =>
				{
					UIToast.Show("+1 BS Coins");
					EventManager.Dispatch("AccountUpdate");
					isRewardedVideo = false;
				}, (string e) =>
				{
					UIToast.Show(e);
					isRewardedVideo = false;
				});
			}
		});
	}

	private void RewardedVideoAborted()
	{
		UIToast.Show(Localization.Get("Cancel"));
		isRewardedVideo = false;
	}

	private void RewardedVideoFailed()
	{
		isRewardedVideo = false;
		UIToast.Show(Localization.Get("Video not available"), 3f);
	}

	[SkipRename]
	public void Close()
	{
	}
}
