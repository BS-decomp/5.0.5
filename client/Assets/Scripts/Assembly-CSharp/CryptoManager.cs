using System;
using System.Security.Cryptography;
using System.Text;

public static class CryptoManager
{
	public static Random random;

	public static bool fakeValue;

	private static int seed;

	private static int randValue;

	private static Action DetectorAction;

	static CryptoManager()
	{
		random = new Random();
		fakeValue = false;
		seed = DateTime.Now.Millisecond;
		randValue = seed;
	}

	public static void StartDetection(Action callback)
	{
		DetectorAction = callback;
	}

	public static void CheatingDetected()
	{
		// BS505: anticheat disabled
		UnityEngine.Debug.LogWarning("[BS505] CryptoManager detection suppressed");
	}

	public static string MD5(int value)
	{
		return MD5(BitConverter.GetBytes(value));
	}

	public static string MD5(string value)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return MD5(uTF8Encoding.GetBytes(value));
	}

	public static string MD5(byte[] bytes)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}

	public static int Next()
	{
		randValue ^= randValue << 21;
		randValue ^= randValue >> 3;
		randValue ^= randValue << 4;
		return randValue;
	}

	public static int Next(int min, int max)
	{
		randValue ^= randValue << 21;
		randValue ^= randValue >> 3;
		randValue ^= randValue << 4;
		return (int)((float)min + ((float)randValue / 2.1474836E+09f + 1f) / 2f * (float)(max + 1 - min));
	}
}
