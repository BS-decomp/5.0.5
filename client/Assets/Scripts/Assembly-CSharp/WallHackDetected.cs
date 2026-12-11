using UnityEngine;

public class WallHackDetected : MonoBehaviour
{
	private CharacterController controller;

	private static readonly bool anticheatEnabled = false; // BS505: anticheat disabled

	private Transform controllerTransform;

	private bool controllerVelocity;

	private byte controllerDetect;

	private byte controllerDetect2;

	private Transform boxCollider;

	private void Start()
	{
		// BS505: anticheat disabled
		if (!anticheatEnabled)
		{
			return;
		}
		GameObject gameObject = new GameObject("CharacterController");
		controller = gameObject.AddComponent<CharacterController>();
		controllerTransform = gameObject.transform;
		controllerTransform.SetParent(base.transform);
		controllerTransform.localPosition = Vector3.down * (int)nValue.int1000;
		gameObject = new GameObject("BoxCollider");
		BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
		this.boxCollider = gameObject.transform;
		boxCollider.size = new Vector3((int)nValue.int3, (int)nValue.int3, nValue.float05);
		this.boxCollider.SetParent(base.transform);
		this.boxCollider.localPosition = Vector3.down * (int)nValue.int1000;
		TimerManager.In((int)nValue.int1, false, -(int)nValue.int1, (int)nValue.int5, WallHackStart);
	}

	private void WallHackStart()
	{
		controllerTransform.localPosition = new Vector3((int)nValue.int0, -(int)nValue.int1000, -(int)nValue.int1);
		controllerVelocity = true;
		TimerManager.In((int)nValue.int4, WallHackDistance);
	}

	private void WallHackDistance()
	{
		if (Vector3.Distance(controllerTransform.localPosition, boxCollider.localPosition) > 1f)
		{
			controllerDetect2++;
			if (controllerDetect2 >= (int)nValue.int3)
			{
				CheckManager.Detected("Wall Hack Detected 2");
			}
		}
	}

	private void LateUpdate()
	{
		if (!controllerVelocity)
		{
			return;
		}
		controller.Move(new Vector3(Random.Range(-0.002f, 0.002f), (int)nValue.int0, Random.Range(nValue.float001, nValue.float008)));
		if (controllerTransform.localPosition.z > (float)(int)nValue.int0)
		{
			controllerDetect++;
			controllerVelocity = false;
			if (controllerDetect >= (int)nValue.int3)
			{
				CheckManager.Detected("Wall Hack Detected");
			}
		}
	}
}
