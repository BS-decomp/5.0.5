using System.Collections.Generic;
using Prime31;

public static class AchievementsManager
{
	private static Dictionary<string, bool> achievements = new Dictionary<string, bool>();

	private static bool isInit = false;

	private static void Init()
	{
		if (isInit)
		{
			return;
		}
		List<GPGAchievementMetadata> allAchievementMetadata = PlayGameServices.getAllAchievementMetadata();
		if (allAchievementMetadata.Count == 0)
		{
			return;
		}
		for (int i = 0; i < allAchievementMetadata.Count; i++)
		{
			if (!achievements.ContainsKey(allAchievementMetadata[i].achievementId))
			{
				achievements.Add(allAchievementMetadata[i].achievementId, allAchievementMetadata[i].state == 0);
			}
		}
		isInit = true;
	}

	public static void UpdateLevel()
	{
		Init();
		if (AccountManager.GetLevel() >= 5)
		{
			unlockAchievement("CgkIm8KC0IsDEAIQAA");
		}
		if (AccountManager.GetLevel() >= 25)
		{
			unlockAchievement("CgkIm8KC0IsDEAIQAQ");
		}
		if (AccountManager.GetLevel() >= 50)
		{
			unlockAchievement("CgkIm8KC0IsDEAIQAg");
		}
		if (AccountManager.GetLevel() >= 75)
		{
			unlockAchievement("CgkIm8KC0IsDEAIQAw");
		}
		if (AccountManager.GetLevel() >= 100)
		{
			unlockAchievement("CgkIm8KC0IsDEAIQBA");
		}
	}

	public static void UpdateMoney()
	{
		Init();
		if (AccountManager.GetGold() > 1000)
		{
			unlockAchievement("CgkIm8KC0IsDEAIQDw");
		}
	}

	private static void unlockAchievement(string id)
	{
		if (!achievements.ContainsKey(id) || !achievements[id])
		{
			PlayGameServices.unlockAchievement(id);
		}
	}

	private static void incrementAchievement(string id, int numSteps)
	{
		if (!achievements.ContainsKey(id) || !achievements[id])
		{
			PlayGameServices.incrementAchievement(id, numSteps);
		}
	}

	public static void UpdateKills(DamageInfo damageInfo)
	{
		Init();
		incrementAchievement("CgkIm8KC0IsDEAIQBQ", 1);
		incrementAchievement("CgkIm8KC0IsDEAIQBg", 1);
		incrementAchievement("CgkIm8KC0IsDEAIQBw", 1);
		incrementAchievement("CgkIm8KC0IsDEAIQCA", 1);
		if (damageInfo.HeadShot)
		{
			incrementAchievement("CgkIm8KC0IsDEAIQCQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQCg", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQCw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQDA", 1);
		}
		if (!PlayerInput.instance.Grounded)
		{
			unlockAchievement("CgkIm8KC0IsDEAIQDQ");
		}
		switch (damageInfo.WeaponID)
		{
		case 1:
			incrementAchievement("CgkIm8KC0IsDEAIQEw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQFA", 1);
			break;
		case 2:
			incrementAchievement("CgkIm8KC0IsDEAIQGQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQGg", 1);
			break;
		case 3:
			incrementAchievement("CgkIm8KC0IsDEAIQEQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQEg", 1);
			break;
		case 4:
			incrementAchievement("CgkIm8KC0IsDEAIQFw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQGA", 1);
			break;
		case 5:
			incrementAchievement("CgkIm8KC0IsDEAIQFQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQFg", 1);
			break;
		case 6:
			incrementAchievement("CgkIm8KC0IsDEAIQGw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQHA", 1);
			break;
		case 7:
			incrementAchievement("CgkIm8KC0IsDEAIQHQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQHg", 1);
			break;
		case 8:
			incrementAchievement("CgkIm8KC0IsDEAIQHw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQIA", 1);
			break;
		case 9:
			incrementAchievement("CgkIm8KC0IsDEAIQIQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQIg", 1);
			break;
		case 10:
			incrementAchievement("CgkIm8KC0IsDEAIQJg", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQJw", 1);
			break;
		case 11:
			incrementAchievement("CgkIm8KC0IsDEAIQKA", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQKQ", 1);
			break;
		case 12:
			incrementAchievement("CgkIm8KC0IsDEAIQIw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQJQ", 1);
			break;
		case 13:
			incrementAchievement("CgkIm8KC0IsDEAIQKg", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQKw", 1);
			break;
		case 14:
			incrementAchievement("CgkIm8KC0IsDEAIQLw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQMA", 1);
			break;
		case 15:
			incrementAchievement("CgkIm8KC0IsDEAIQLQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQLg", 1);
			break;
		case 16:
			incrementAchievement("CgkIm8KC0IsDEAIQMQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQMg", 1);
			break;
		case 18:
			incrementAchievement("CgkIm8KC0IsDEAIQMw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQNA", 1);
			break;
		case 19:
			incrementAchievement("CgkIm8KC0IsDEAIQNQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQNg", 1);
			break;
		case 21:
			incrementAchievement("CgkIm8KC0IsDEAIQNw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQOA", 1);
			break;
		case 22:
			incrementAchievement("CgkIm8KC0IsDEAIQOg", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQOQ", 1);
			break;
		case 23:
			incrementAchievement("CgkIm8KC0IsDEAIQOw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQPA", 1);
			break;
		case 24:
			incrementAchievement("CgkIm8KC0IsDEAIQPQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQPg", 1);
			break;
		case 25:
			incrementAchievement("CgkIm8KC0IsDEAIQPw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQQA", 1);
			break;
		case 26:
			incrementAchievement("CgkIm8KC0IsDEAIQQQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQQg", 1);
			break;
		case 27:
			incrementAchievement("CgkIm8KC0IsDEAIQQw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQRA", 1);
			break;
		case 28:
			incrementAchievement("CgkIm8KC0IsDEAIQRQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQRg", 1);
			break;
		case 29:
			incrementAchievement("CgkIm8KC0IsDEAIQRw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQSA", 1);
			break;
		case 30:
			incrementAchievement("CgkIm8KC0IsDEAIQSQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQSg", 1);
			break;
		case 36:
			incrementAchievement("CgkIm8KC0IsDEAIQSw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQTA", 1);
			break;
		case 37:
			incrementAchievement("CgkIm8KC0IsDEAIQTQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQTg", 1);
			break;
		case 38:
			incrementAchievement("CgkIm8KC0IsDEAIQTw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQUA", 1);
			break;
		case 39:
			incrementAchievement("CgkIm8KC0IsDEAIQUQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQUg", 1);
			break;
		case 41:
			incrementAchievement("CgkIm8KC0IsDEAIQVQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQVg", 1);
			break;
		case 42:
			incrementAchievement("CgkIm8KC0IsDEAIQVw", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQWA", 1);
			break;
		case 43:
			incrementAchievement("CgkIm8KC0IsDEAIQWQ", 1);
			incrementAchievement("CgkIm8KC0IsDEAIQWg", 1);
			break;
		case 17:
		case 20:
		case 31:
		case 32:
		case 33:
		case 34:
		case 35:
		case 40:
			break;
		}
	}
}
