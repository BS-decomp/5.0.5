using UnityEngine;

public class OverridableMonoBehaviour : MonoBehaviour
{
	protected virtual void Awake()
	{
		UpdateManager.Add(this);
	}

	public virtual void UpdateMe()
	{
	}

	public virtual void FixedUpdateMe()
	{
	}

	public virtual void LateUpdateMe()
	{
	}
}
