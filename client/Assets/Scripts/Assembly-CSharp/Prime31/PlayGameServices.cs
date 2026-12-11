using System;
using System.Collections.Generic;
using UnityEngine;

namespace Prime31
{
	public class PlayGameServices
	{
		private static AndroidJavaObject _plugin;

		static PlayGameServices()
		{
			// BS505: com.prime31.PlayGameServicesPlugin is absent from the APK. Sign-in,
			// achievements and leaderboards are off: _plugin stays null and every method
			// below returns early.
			try
			{
				Debug.Log("[BS505] PlayGameServices disabled (no Java SDK)");
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[BS505] PlayGameServices log failed: " + ex.Message);
			}
		}

		public static string getGamesServerAuthCode(string serverClientId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return default;
			}
			if (Application.platform != RuntimePlatform.Android)
			{
				return null;
			}
			return _plugin.Call<string>("getGamesServerAuthCode", new object[1] { serverClientId });
		}

		private static void getGamesServerAuthCode2(string serverClientId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("getGamesServerAuthCode2", serverClientId);
			}
		}

		public static void setAchievementToastSettings(GPGToastPlacement placement, int offset)
		{
			setToastSettings(placement);
		}

		public static void setWelcomeBackToastSettings(GPGToastPlacement placement, int offset)
		{
			setToastSettings(placement);
		}

		public static void setMaxSnapshotConflictResolveRetries(int maxRetries)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("setMaxSnapshotConflictResolveRetries", maxRetries);
			}
		}

		public static void enableDebugLog(bool shouldEnable)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("enableDebugLog", shouldEnable);
			}
		}

		public static void setToastSettings(GPGToastPlacement placement)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("setToastSettings", (int)placement);
			}
		}

		public static string getLaunchInvitation()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return default;
			}
			if (Application.platform != RuntimePlatform.Android)
			{
				return null;
			}
			return _plugin.Call<string>("getLaunchInvitation", new object[0]);
		}

		public static void init(string clientId, bool requestAppStateScope, bool fetchMetadataAfterAuthentication = true, bool pauseUnityWhileShowingFullScreenViews = true)
		{
		}

		public static void attemptSilentAuthentication()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("attemptSilentAuthentication");
			}
		}

		public static void authenticate()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("authenticate");
			}
		}

		public static void signOut()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("signOut");
			}
		}

		public static bool isSignedIn()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return default;
			}
			if (Application.platform != RuntimePlatform.Android)
			{
				return false;
			}
			return _plugin.Call<bool>("isSignedIn", new object[0]);
		}

		public static GPGPlayerInfo getLocalPlayerInfo()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return new GPGPlayerInfo();
			}
			GPGPlayerInfo result = new GPGPlayerInfo();
			if (Application.platform != RuntimePlatform.Android)
			{
				return result;
			}
			string json = _plugin.Call<string>("getLocalPlayerInfo", new object[0]);
			return Json.decode<GPGPlayerInfo>(json);
		}

		public static void loadPlayer(string playerId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadPlayer", playerId);
			}
		}

		public static void loadPlayerStats(bool forceReload = false)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadPlayerStats", forceReload);
			}
		}

		public static void reloadAchievementAndLeaderboardData()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadBasicModelData");
			}
		}

		public static void loadProfileImageForUri(string uri)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadProfileImageForUri", uri);
			}
		}

		public static void showShareDialog(string prefillText = null, string urlToShare = null)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showShareDialog", prefillText, urlToShare);
			}
		}

		public static void showVideoCaptureOverlay()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showVideoCaptureOverlay");
			}
		}

		public static void showAchievements()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showAchievements");
			}
		}

		public static void revealAchievement(string achievementId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("revealAchievement", achievementId);
			}
		}

		public static void unlockAchievement(string achievementId, bool showsCompletionNotification = true)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("unlockAchievement", achievementId, showsCompletionNotification);
			}
		}

		public static void incrementAchievement(string achievementId, int numSteps)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("incrementAchievement", achievementId, numSteps);
			}
		}

		public static void setAchievementSteps(string achievementId, int numStep)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("setAchievementSteps", achievementId, numStep);
			}
		}

		public static List<GPGAchievementMetadata> getAllAchievementMetadata()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return new List<GPGAchievementMetadata>();
			}
			if (Application.platform != RuntimePlatform.Android)
			{
				return new List<GPGAchievementMetadata>();
			}
			string json = _plugin.Call<string>("getAllAchievementMetadata", new object[0]);
			return Json.decode<List<GPGAchievementMetadata>>(json);
		}

		public static void showLeaderboard(string leaderboardId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showLeaderboard", leaderboardId);
			}
		}

		public static void showLeaderboard(string leaderboardId, GPGLeaderboardTimeScope timeScope)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showLeaderboardWithTimeScope", leaderboardId, (int)timeScope);
			}
		}

		public static void showLeaderboards()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showLeaderboards");
			}
		}

		public static void submitScore(string leaderboardId, long score, string scoreTag = "")
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("submitScore", leaderboardId, score, scoreTag);
			}
		}

		public static void loadScoresForLeaderboard(string leaderboardId, GPGLeaderboardTimeScope timeScope, bool isSocial, bool personalWindow)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadScoresForLeaderboard", leaderboardId, (int)timeScope, isSocial, personalWindow);
			}
		}

		public static void loadMoreScoresForLeaderboard(string leaderboardId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadMoreScoresForLeaderboard", leaderboardId);
			}
		}

		public static void loadCurrentPlayerLeaderboardScore(string leaderboardId, GPGLeaderboardTimeScope timeScope, bool isSocial)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadCurrentPlayerLeaderboardScore", leaderboardId, (int)timeScope, isSocial);
			}
		}

		public static List<GPGLeaderboardMetadata> getAllLeaderboardMetadata()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return new List<GPGLeaderboardMetadata>();
			}
			if (Application.platform != RuntimePlatform.Android)
			{
				return new List<GPGLeaderboardMetadata>();
			}
			string json = _plugin.Call<string>("getAllLeaderboardMetadata", new object[0]);
			return Json.decode<List<GPGLeaderboardMetadata>>(json);
		}

		public static void loadAllEvents()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadAllEvents");
			}
		}

		public static void incrementEvent(string eventId, int steps)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android && steps > 0)
			{
				_plugin.Call("incrementEvent", eventId, steps);
			}
		}

		[Obsolete("Google has deprecated Quests. http://bit.ly/2nPCO8d")]
		public static void loadAllQuests()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadAllQuests");
			}
		}

		[Obsolete("Google has deprecated Quests. http://bit.ly/2nPCO8d")]
		public static void showStateChangedPopup(string questId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showStateChangedPopup", questId);
			}
		}

		[Obsolete("Google has deprecated Quests. http://bit.ly/2nPCO8d")]
		public static void showQuestList()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showQuestList");
			}
		}

		[Obsolete("Google has deprecated Quests. http://bit.ly/2nPCO8d")]
		public static void claimQuestMilestone(string questId, string questMilestoneId)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("claimQuest", questId, questMilestoneId);
			}
		}

		public static void showSnapshotList(int maxSavedGamesToShow, string title, bool allowAddButton, bool allowDelete)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("showSnapshotList", maxSavedGamesToShow, title, allowAddButton, allowDelete);
			}
		}

		public static void saveSnapshot(string snapshotName, bool createIfMissing, byte[] data, string description, GPGSnapshotConflictPolicy conflictPolicy = GPGSnapshotConflictPolicy.MostRecentlyModified, long playedTimeMilliseconds = 0, long progressValue = -1)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("saveSnapshot", snapshotName, createIfMissing, data, description, (int)conflictPolicy, playedTimeMilliseconds, progressValue);
			}
		}

		public static void loadSnapshot(string snapshotName)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("loadSnapshot", snapshotName);
			}
		}

		public static void deleteSnapshot(string snapshotName)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("deleteSnapshot", snapshotName);
			}
		}
	}
}
