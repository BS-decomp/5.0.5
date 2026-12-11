using UnityEngine;

public class SurfFinish : MonoBehaviour
{
	public CryptoInt XP;

	private void OnTriggerEnter(Collider other)
	{
		PlayerInput component = other.GetComponent<PlayerInput>();
		if (component != null)
		{
			SurfMode.FinishMap(XP);
		}
	}
}
