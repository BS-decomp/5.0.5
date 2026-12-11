using System.Reflection;
using FreeJSON;
using UnityEngine;

public class nValue : MonoBehaviour
{
	public static CryptoInt int0 = 0;

	public static CryptoInt int1 = 1;

	public static CryptoInt int2 = 2;

	public static CryptoInt int3 = 3;

	public static CryptoInt int4 = 4;

	public static CryptoInt int5 = 5;

	public static CryptoInt int6 = 6;

	public static CryptoInt int7 = 7;

	public static CryptoInt int8 = 8;

	public static CryptoInt int9 = 9;

	public static CryptoInt int10 = 10;

	public static CryptoInt int12 = 12;

	public static CryptoInt int15 = 15;

	public static CryptoInt int17 = 17;

	public static CryptoInt int20 = 20;

	public static CryptoInt int23 = 23;

	public static CryptoInt int30 = 30;

	public static CryptoInt int35 = 35;

	public static CryptoInt int40 = 40;

	public static CryptoInt int50 = 50;

	public static CryptoInt int55 = 55;

	public static CryptoInt int60 = 60;

	public static CryptoInt int80 = 80;

	public static CryptoInt int90 = 90;

	public static CryptoInt int100 = 100;

	public static CryptoInt int120 = 120;

	public static CryptoInt int150 = 150;

	public static CryptoInt int200 = 200;

	public static CryptoInt int300 = 300;

	public static CryptoInt int360 = 360;

	public static CryptoInt int500 = 500;

	public static CryptoInt int900 = 900;

	public static CryptoInt int1000 = 1000;

	public static CryptoInt int10000 = 10000;

	public static CryptoInt int15000 = 15000;

	public static CryptoFloat float0 = 0f;

	public static CryptoFloat float1 = 1f;

	public static CryptoFloat float01 = 0.1f;

	public static CryptoFloat float02 = 0.2f;

	public static CryptoFloat float03 = 0.3f;

	public static CryptoFloat float04 = 0.4f;

	public static CryptoFloat float05 = 0.5f;

	public static CryptoFloat float07 = 0.7f;

	public static CryptoFloat float08 = 0.8f;

	public static CryptoFloat float12 = 1.2f;

	public static CryptoFloat float15 = 1.5f;

	public static CryptoFloat float45 = 45f;

	public static CryptoFloat float60 = 60f;

	public static CryptoFloat float149 = 1.49f;

	public static CryptoFloat float001 = 0.01f;

	public static CryptoFloat float005 = 0.05f;

	public static CryptoFloat float008 = 0.08f;

	public static CryptoFloat float002 = 0.02f;

	public static CryptoFloat float013 = 0.13f;

	public static CryptoFloat float015 = 0.15f;

	public static CryptoFloat float016 = 0.16f;

	public static CryptoFloat float017 = 0.17f;

	public static CryptoFloat float018 = 0.18f;

	public static CryptoFloat float019 = 0.19f;

	public static CryptoFloat float025 = 0.25f;

	public static CryptoFloat float0001 = 0.001f;

	public static CryptoFloat float0002 = 0.002f;

	public static CryptoFloat float0004 = 0.004f;

	public static CryptoFloat float0025 = 0.025f;

	public static CryptoFloat float0125 = 0.125f;

	public static CryptoFloat float0375 = 0.375f;

	public static CryptoFloat float0745 = 0.745f;

	public static CryptoFloat float00001 = 0.0001f;

	public static CryptoFloat float00016 = 0.0016f;

	public static CryptoFloat float000001 = 1E-05f;

	public static CryptoFloat gravity = -9.81f;

	private static nValue instance;

	private void Start()
	{
		if (instance == null)
		{
			instance = this;
			Object.DontDestroyOnLoad(base.gameObject);
			LoadFile();
			TimerManager.In(float1, false, -(int)int1, (int)int5, CheckDefaultValues);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void CheckDefaultValues()
	{
		if (Time.timeScale != (float)float1 || Time.fixedDeltaTime != (float)float002 || Physics.gravity.ToString() != "(0.0, -9.8, 0.0)")
		{
			Detected("Error Value 1");
		}
	}

	[ContextMenu("Load File")]
	private void LoadFile()
	{
		JsonObject jsonObject = null;
		try
		{
			jsonObject = JsonObject.Parse(Utils.XOR((Resources.Load("Others/nValue") as TextAsset).text));
		}
		catch
		{
			CheckManager.Detected("Value Error");
			return;
		}
		if (jsonObject.Length < 60)
		{
			Detected("Error Value 2");
		}
		for (int i = 0; i < jsonObject.Length; i++)
		{
			FieldInfo field = GetType().GetField(jsonObject.GetKey(i));
			if (field != null)
			{
				if (jsonObject.GetKey(i).Contains("int"))
				{
					CryptoInt cryptoInt = jsonObject.Get<int>(jsonObject.GetKey(i));
					CryptoInt cryptoInt2 = (CryptoInt)field.GetValue(null);
					if ((int)cryptoInt != (int)cryptoInt2)
					{
						Detected("Error Value 3");
					}
					field.SetValue(null, cryptoInt);
				}
				else
				{
					CryptoFloat cryptoFloat = jsonObject.Get<float>(jsonObject.GetKey(i));
					CryptoFloat cryptoFloat2 = (CryptoFloat)field.GetValue(null);
					if ((float)cryptoFloat != (float)cryptoFloat2)
					{
						Detected("Error Value 4");
					}
					field.SetValue(null, cryptoFloat);
				}
			}
			else
			{
				Detected("Error Value 5");
			}
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		LoadFile();
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			LoadFile();
		}
	}

	private void Detected(string text)
	{
		// BS505: anticheat disabled - nValue.txt decoding and assignments above are kept intact
	}
}
