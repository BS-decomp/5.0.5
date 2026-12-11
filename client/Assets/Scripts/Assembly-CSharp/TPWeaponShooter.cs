using UnityEngine;

public class TPWeaponShooter : TimerBehaviour
{
	[Header("Weapon")]
	public int WeaponID;

	public int WeaponSkin;

	public byte[] WeaponStickers;

	public MeshAtlas[] WeaponAtlas;

	public bool isMuzzle = true;

	public Transform Muzzle;

	[Header("FireStat")]
	public bool FireStat;

	public GameObject FireStatModel;

	public MeshAtlas[] FireStatCounters;

	private int FireStatValue = -1;

	[Header("Stickers")]
	public MeshAtlas[] Stickers;

	[Header("Others")]
	public bool CanSound = true;

	public nTimer Timer;

	private PlayerSkin PlayerSkin;

	private WeaponSound FireSound;

	private WeaponSound ReloadSound;

	private Vector3 defaultPosition;

	private Quaternion defaultRotation;

	[Header("Two Handed Weapon")]
	public bool TwoHandedWeapon;

	public GameObject TwoWeapon;

	public Transform TwoMuzzle;

	public Vector3 TwoWeaponPosition;

	public Vector3 TwoWeaponRotation;

	private bool isFireTwoWeapon;

	private Transform cachedTransform;

	private GameObject cachedGameObject;

	public void Init(int weaponID, int weaponSkin, PlayerSkin playerSkin)
	{
		cachedGameObject = base.gameObject;
		cachedTransform = base.transform;
		defaultPosition = cachedTransform.localPosition;
		defaultRotation = cachedTransform.localRotation;
		PlayerSkin = playerSkin;
		WeaponID = weaponID;
		WeaponSkin = weaponSkin;
		FireSound = WeaponManager.GetWeaponData(weaponID).FireSound;
		ReloadSound = WeaponManager.GetWeaponData(weaponID).ReloadSound;
		UpdateSkin();
		SetTwoWeapon();
	}

	public void Active()
	{
		cachedGameObject.SetActive(true);
		if (TwoHandedWeapon)
		{
			TwoWeapon.SetActive(true);
		}
	}

	public void Deactive()
	{
		cachedGameObject.SetActive(false);
		if (TwoHandedWeapon)
		{
			TwoWeapon.SetActive(false);
		}
	}

	public void Fire(bool isVisible)
	{
		if (isVisible && isMuzzle)
		{
			if (TwoHandedWeapon && isFireTwoWeapon)
			{
				TwoMuzzle.gameObject.SetActive(true);
				Timer.In(0.05f, () =>
				{
					TwoMuzzle.gameObject.SetActive(false);
				});
			}
			else
			{
				Muzzle.gameObject.SetActive(true);
				Timer.In(0.05f, () =>
				{
					Muzzle.gameObject.SetActive(false);
				});
			}
			if (TwoHandedWeapon)
			{
				isFireTwoWeapon = !isFireTwoWeapon;
			}
		}
		if (CanSound)
		{
			PlayerSkin.Sounds.Play(FireSound);
		}
	}

	public void Reload()
	{
		if (CanSound)
		{
			PlayerSkin.Sounds.Play(ReloadSound, 0.2f);
		}
	}

	public void UpdateSkin()
	{
		string text = WeaponID + "-" + WeaponSkin;
		for (int i = 0; i < WeaponAtlas.Length; i++)
		{
			if (WeaponAtlas[i].spriteName != text)
			{
				MeshAtlas meshAtlas = WeaponAtlas[i];
				meshAtlas.spriteName = text;
			}
		}
	}

	public void SetFireStat(int firestat)
	{
		if (firestat >= -1)
		{
			FireStat = true;
			FireStatModel.SetActive(true);
			UpdateFireStat(firestat);
		}
	}

	public void UpdateFireStat1()
	{
		if (FireStat)
		{
			UpdateFireStat(FireStatValue + 1);
		}
	}

	public void UpdateFireStat(int counter)
	{
		if (FireStat && FireStatValue != counter)
		{
			FireStatValue = counter;
			string text = counter.ToString("D6");
			for (int i = 0; i < FireStatCounters.Length; i++)
			{
				FireStatCounters[i].spriteName = "f" + text[i];
			}
		}
	}

	public void SetParent(Transform p1, Transform p2)
	{
		if (cachedTransform.parent != p1)
		{
			cachedTransform.SetParent(p1);
			cachedTransform.localPosition = defaultPosition;
			cachedTransform.localRotation = defaultRotation;
		}
		if (TwoHandedWeapon && TwoWeapon.transform.parent != p2)
		{
			TwoWeapon.transform.SetParent(p2);
			TwoWeapon.transform.localPosition = TwoWeaponPosition;
			TwoWeapon.transform.localEulerAngles = TwoWeaponRotation;
		}
	}

	public void SetTwoWeapon()
	{
		if (TwoHandedWeapon)
		{
			TwoWeapon.transform.SetParent(PlayerSkin.PlayerTwoWeaponRoot);
			TwoWeapon.transform.localPosition = TwoWeaponPosition;
			TwoWeapon.transform.localEulerAngles = TwoWeaponRotation;
		}
	}

	public void SetDissolveEffect(bool active, Material mat)
	{
		if (active)
		{
			if (FireStat)
			{
				FireStatModel.SetActive(false);
			}
			for (int i = 0; i < WeaponAtlas.Length; i++)
			{
				WeaponAtlas[i].meshRenderer.material = mat;
			}
		}
		else
		{
			if (FireStat)
			{
				FireStatModel.SetActive(true);
			}
			for (int j = 0; j < WeaponAtlas.Length; j++)
			{
				WeaponAtlas[j].meshRenderer.material = WeaponAtlas[j].atlas.spriteMaterial;
			}
		}
	}

	public void SetStickers(byte[] stickers)
	{
		if (stickers == null || stickers.Length == 0)
		{
			for (int i = 0; i < Stickers.Length; i++)
			{
				Stickers[i].cachedGameObject.SetActive(false);
			}
			return;
		}
		if (CheckStickers(WeaponStickers, stickers))
		{
			for (int j = 0; j < Stickers.Length; j++)
			{
				Stickers[j].cachedGameObject.SetActive(false);
			}
		}
		int num = 0;
		for (int k = 0; k < stickers.Length / 2; k++)
		{
			Stickers[stickers[num] - 1].cachedGameObject.SetActive(true);
			Stickers[stickers[num] - 1].spriteName = stickers[num + 1].ToString();
			num += 2;
		}
		WeaponStickers = stickers;
	}

	private bool CheckStickers(byte[] a1, byte[] a2)
	{
		if (a1 == null || a2 == null)
		{
			return false;
		}
		if (a1.Length != a2.Length)
		{
			return false;
		}
		for (int i = 0; i < a1.Length; i++)
		{
			if (a1[i] != a2[i])
			{
				return false;
			}
		}
		return true;
	}
}
