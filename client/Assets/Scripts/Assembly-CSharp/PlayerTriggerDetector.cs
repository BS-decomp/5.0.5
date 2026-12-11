using UnityEngine;

public class PlayerTriggerDetector : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (!other.isTrigger)
		{
			DamageInfo damageInfo = DamageInfo.Get(nValue.int10000, Vector3.zero, Team.None, nValue.int0, nValue.int0, -(int)nValue.int1, false);
			PlayerInput.instance.Damage(damageInfo);
		}
	}
}
