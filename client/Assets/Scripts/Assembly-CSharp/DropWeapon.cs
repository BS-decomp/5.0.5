using UnityEngine;

public class DropWeapon : MonoBehaviour
{
	public int ID;

	[SelectedWeapon]
	public int weaponID;

	public GameObject Weapon;

	public MeshAtlas[] WeaponAtlas;

	public MeshAtlas[] Stickers;

	public GameObject FireStat;

	public MeshAtlas[] FireStatCounters;

	public bool DestroyDrop;

	public float DestroyTime = -1f;

	public bool CustomData;

	public WeaponCustomData Data = new WeaponCustomData();

	private bool isEnterTrigger;

	private int TimerID;

	private int EventID;

	private void OnEnable()
	{
		EventID = EventManager.AddListener<DamageInfo>("DeadPlayer", OnDeadPlayer);
		if (DestroyTime > 0f)
		{
			TimerID = TimerManager.In(DestroyTime, DestroyWeapon);
		}
	}

	private void OnDisable()
	{
		Deactive();
		EventManager.ClearEvent(EventID);
		TimerManager.Cancel(TimerID);
	}

	private void GetButtonDown(string name)
	{
		if (isEnterTrigger && name == "Use")
		{
			DropWeaponManager.PickupWeapon(ID);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			PlayerInput component = other.GetComponent<PlayerInput>();
			if (component != null)
			{
				isEnterTrigger = true;
				InputManager.GetButtonDownEvent += GetButtonDown;
				UIControllerList.Use.cachedGameObject.SetActive(true);
				UIControllerList.UseText.text = Localization.Get("Pick up") + " " + WeaponManager.GetWeaponName(weaponID);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (isEnterTrigger && other.CompareTag("Player"))
		{
			PlayerInput component = other.GetComponent<PlayerInput>();
			if (component != null)
			{
				Deactive();
			}
		}
	}

	private void OnDeadPlayer(DamageInfo info)
	{
		Deactive();
	}

	private void Deactive()
	{
		InputManager.GetButtonDownEvent -= GetButtonDown;
		if (isEnterTrigger)
		{
			UIControllerList.Use.cachedGameObject.SetActive(false);
			UIControllerList.UseText.text = string.Empty;
		}
		isEnterTrigger = false;
	}

	public void OnDropWeapon()
	{
		WeaponData weaponData = WeaponManager.GetWeaponData(weaponID);
		PlayerInput.instance.PlayerWeapon.DropWeapon(weaponData.Type);
		WeaponManager.SetSelectWeapon(weaponData.Type, weaponData.ID);
		PlayerInput.instance.PlayerWeapon.UpdateWeapon(weaponData.Type, false, (!CustomData) ? null : Data);
		Deactive();
		if (DestroyDrop)
		{
			DestroyWeapon();
		}
	}

	public void DestroyWeapon()
	{
		PoolManager.Despawn(weaponID + "-Drop", Weapon);
	}
}
