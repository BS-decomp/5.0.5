using DG.Tweening;
using UnityEngine;

public class UICrosshair : MonoBehaviour
{
	public GameObject Crosshair;

	public UISprite LeftSprite;

	public UISprite RightSprite;

	public UISprite TopSprite;

	public UISprite BottomSprite;

	public UISprite PointSprite;

	public CryptoFloat MaxAccuracy;

	public CryptoFloat Accuracy;

	private Vector2 FireAccuracy;

	public CryptoInt AccuracyWidth = 1600;

	public CryptoInt AccuracyHeight = 960;

	private Tweener Tween;

	[Header("Hit Settings")]
	public UIWidget HitSprite;

	public float HitDuration;

	private Tweener HitTween;

	private bool HitMarker = true;

	[Header("Scope")]
	public GameObject RifleScope;

	private bool isDynamic = true;

	public CryptoInt Gap;

	private static UICrosshair instance;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		EventManager.AddListener("UpdateSettings", UpdateSettings);
		UpdateSettings();
		Tween = DOTween.To(() => Accuracy, (float x) =>
		{
			Accuracy = x;
		}, (int)nValue.int5, (int)nValue.int1).SetAutoKill(false);
		Tween.OnUpdate(() =>
		{
			if (isDynamic)
			{
				LeftSprite.cachedTransform.localPosition = Vector3.left * ((float)Accuracy + (float)(int)Gap);
				RightSprite.cachedTransform.localPosition = Vector3.right * ((float)Accuracy + (float)(int)Gap);
				TopSprite.cachedTransform.localPosition = Vector3.up * ((float)Accuracy + (float)(int)Gap);
				BottomSprite.cachedTransform.localPosition = Vector3.down * ((float)Accuracy + (float)(int)Gap);
			}
		});
		HitTween = DOTween.To(() => HitSprite.alpha, (float x) =>
		{
			HitSprite.alpha = x;
		}, (int)nValue.int0, HitDuration).SetAutoKill(false);
	}

	public static void SetAccuracy(float accuracy)
	{
		float num = accuracy * (float)nValue.float15;
		instance.Tween.ChangeEndValue(num, true);
		instance.Accuracy = num;
		instance.UpdateCrosshair();
		if (!instance.isDynamic)
		{
			instance.LeftSprite.cachedTransform.localPosition = Vector3.left * (num + (float)(int)instance.Gap);
			instance.RightSprite.cachedTransform.localPosition = Vector3.right * (num + (float)(int)instance.Gap);
			instance.TopSprite.cachedTransform.localPosition = Vector3.up * (num + (float)(int)instance.Gap);
			instance.BottomSprite.cachedTransform.localPosition = Vector3.down * (num + (float)(int)instance.Gap);
		}
	}

	public static Vector2 Fire(float accuracy)
	{
		instance.FireAccuracy = Vector3.zero;
		if (accuracy != (float)(int)nValue.int0)
		{
			instance.FireAccuracy = new Vector2((float)instance.Accuracy / (float)(int)instance.AccuracyWidth, (float)instance.Accuracy / (float)(int)instance.AccuracyHeight);
			UICrosshair uICrosshair = instance;
			uICrosshair.Accuracy = (float)uICrosshair.Accuracy + accuracy * (float)nValue.float15;
			instance.Accuracy = Mathf.Min(instance.Accuracy, instance.MaxAccuracy);
			instance.UpdateCrosshair();
		}
		return instance.FireAccuracy;
	}

	private void UpdateCrosshair()
	{
		Tween.ChangeStartValue((float)Accuracy).Restart();
	}

	public static void Hit()
	{
		if (instance.HitMarker)
		{
			instance.HitSprite.alpha = (int)nValue.int1;
			instance.HitTween.ChangeStartValue(instance.HitSprite.alpha).Restart();
		}
	}

	public static void SetActiveScope(bool active)
	{
		instance.RifleScope.SetActive(active);
		SetActiveCrosshair(!active);
	}

	public static void SetActiveCrosshair(bool active)
	{
		try
		{
			instance.Crosshair.SetActive(active);
		}
		catch
		{
		}
	}

	private void UpdateSettings()
	{
		HitMarker = Settings.HitMarker;
		int num = Mathf.FloorToInt(PlayerPrefs.GetFloat("CrosshairSize", 0.2f) * 40f + 4f);
		LeftSprite.width = num;
		RightSprite.width = num;
		TopSprite.height = num;
		BottomSprite.height = num;
		int num2 = Mathf.FloorToInt(PlayerPrefs.GetFloat("CrosshairThickness", 0.1f) * 20f + 2f);
		LeftSprite.height = num2;
		RightSprite.height = num2;
		TopSprite.width = num2;
		BottomSprite.width = num2;
		PointSprite.width = num2;
		PointSprite.height = num2;
		Gap = Mathf.FloorToInt(PlayerPrefs.GetFloat("CrosshairGap", 0f) * 20f);
		LeftSprite.cachedTransform.localPosition = Vector3.left * ((float)Accuracy + (float)(int)Gap);
		RightSprite.cachedTransform.localPosition = Vector3.right * ((float)Accuracy + (float)(int)Gap);
		TopSprite.cachedTransform.localPosition = Vector3.up * ((float)Accuracy + (float)(int)Gap);
		BottomSprite.cachedTransform.localPosition = Vector3.down * ((float)Accuracy + (float)(int)Gap);
		float alpha = PlayerPrefs.GetFloat("CrosshairAlpha", 1f);
		LeftSprite.alpha = alpha;
		RightSprite.alpha = alpha;
		TopSprite.alpha = alpha;
		BottomSprite.alpha = alpha;
		PointSprite.alpha = alpha;
		string[] array = PlayerPrefs.GetString("CrosshairColor", "1|1|1|1").Split("|"[0]);
		Color color = new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
		LeftSprite.color = color;
		RightSprite.color = color;
		TopSprite.color = color;
		BottomSprite.color = color;
		PointSprite.color = color;
		PointSprite.cachedGameObject.SetActive(PlayerPrefs.GetInt("CrosshairPoint", 0) == 1);
		bool flag = PlayerPrefs.GetInt("CrosshairEnable", 1) == 1;
		LeftSprite.cachedGameObject.SetActive(flag);
		RightSprite.cachedGameObject.SetActive(flag);
		TopSprite.cachedGameObject.SetActive(flag);
		BottomSprite.cachedGameObject.SetActive(flag);
		isDynamic = PlayerPrefs.GetInt("CrosshairDynamics", 1) == 1;
	}
}
