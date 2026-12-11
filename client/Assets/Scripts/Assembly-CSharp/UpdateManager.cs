using UnityEngine;

public class UpdateManager : MonoBehaviour
{
	private static UpdateManager instance;

	private int regularUpdateArrayCount;

	private int fixedUpdateArrayCount;

	private int lateUpdateArrayCount;

	private OverridableMonoBehaviour[] regularArray = new OverridableMonoBehaviour[0];

	private OverridableMonoBehaviour[] fixedArray = new OverridableMonoBehaviour[0];

	private OverridableMonoBehaviour[] lateArray = new OverridableMonoBehaviour[0];

	public UpdateManager()
	{
		instance = this;
	}

	public static void Add(OverridableMonoBehaviour behaviour)
	{
		instance.AddItem(behaviour);
	}

	public static void Remove(OverridableMonoBehaviour behaviour)
	{
		instance.RemoveItem(behaviour);
	}

	private void AddItem(OverridableMonoBehaviour behaviour)
	{
		if (behaviour.GetType().GetMethod("UpdateMe").DeclaringType != typeof(OverridableMonoBehaviour))
		{
			regularArray = ExtendAndAddItemToArray(regularArray, behaviour);
			regularUpdateArrayCount++;
		}
		if (behaviour.GetType().GetMethod("FixedUpdateMe").DeclaringType != typeof(OverridableMonoBehaviour))
		{
			fixedArray = ExtendAndAddItemToArray(fixedArray, behaviour);
			fixedUpdateArrayCount++;
		}
		if (behaviour.GetType().GetMethod("LateUpdateMe").DeclaringType != typeof(OverridableMonoBehaviour))
		{
			lateArray = ExtendAndAddItemToArray(lateArray, behaviour);
			lateUpdateArrayCount++;
		}
	}

	public OverridableMonoBehaviour[] ExtendAndAddItemToArray(OverridableMonoBehaviour[] original, OverridableMonoBehaviour itemToAdd)
	{
		int num = original.Length;
		OverridableMonoBehaviour[] array = new OverridableMonoBehaviour[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = original[i];
		}
		array[array.Length - 1] = itemToAdd;
		return array;
	}

	private void RemoveItem(OverridableMonoBehaviour behaviour)
	{
		if (CheckIfArrayContainsItem(regularArray, behaviour))
		{
			regularArray = ShrinkAndRemoveItemToArray(regularArray, behaviour);
			regularUpdateArrayCount--;
		}
		if (CheckIfArrayContainsItem(fixedArray, behaviour))
		{
			fixedArray = ShrinkAndRemoveItemToArray(fixedArray, behaviour);
			fixedUpdateArrayCount--;
		}
		if (CheckIfArrayContainsItem(lateArray, behaviour))
		{
			lateArray = ShrinkAndRemoveItemToArray(lateArray, behaviour);
			lateUpdateArrayCount--;
		}
	}

	public bool CheckIfArrayContainsItem(OverridableMonoBehaviour[] arrayToCheck, OverridableMonoBehaviour objectToCheckFor)
	{
		int num = arrayToCheck.Length;
		for (int i = 0; i < num; i++)
		{
			if (objectToCheckFor == arrayToCheck[i])
			{
				return true;
			}
		}
		return false;
	}

	public OverridableMonoBehaviour[] ShrinkAndRemoveItemToArray(OverridableMonoBehaviour[] original, OverridableMonoBehaviour itemToRemove)
	{
		int num = original.Length;
		OverridableMonoBehaviour[] array = new OverridableMonoBehaviour[num - 1];
		for (int i = 0; i < num; i++)
		{
			if (!(original[i] == itemToRemove))
			{
				array[i] = original[i];
			}
		}
		return array;
	}

	private void Update()
	{
		if (regularUpdateArrayCount == 0)
		{
			return;
		}
		for (int i = 0; i < regularUpdateArrayCount; i++)
		{
			if (!(regularArray[i] == null))
			{
				regularArray[i].UpdateMe();
			}
		}
	}

	private void FixedUpdate()
	{
		if (fixedUpdateArrayCount == 0)
		{
			return;
		}
		for (int i = 0; i < fixedUpdateArrayCount; i++)
		{
			if (!(fixedArray[i] == null))
			{
				fixedArray[i].FixedUpdateMe();
			}
		}
	}

	private void LateUpdate()
	{
		if (lateUpdateArrayCount == 0)
		{
			return;
		}
		for (int i = 0; i < lateUpdateArrayCount; i++)
		{
			if (!(lateArray[i] == null))
			{
				lateArray[i].LateUpdateMe();
			}
		}
	}
}
