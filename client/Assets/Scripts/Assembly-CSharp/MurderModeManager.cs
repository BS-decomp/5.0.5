using System.Collections.Generic;
using UnityEngine;

public class MurderModeManager : MonoBehaviour
{
	public List<MurderModeItem> Weapons = new List<MurderModeItem>();

	private void Start()
	{
	}

	public static void CreateWeapon(Vector3 pos, int id)
	{
	}

	public static void DeleteWeapon(int id)
	{
	}

	public static void DeleteAll()
	{
	}

	public static bool Contains(int id)
	{
		return false;
	}
}
