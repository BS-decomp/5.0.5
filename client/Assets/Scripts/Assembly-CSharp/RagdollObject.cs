using UnityEngine;

public class RagdollObject : MonoBehaviour
{
	public float force;

	public Rigidbody[] playerLimbs;

	public MeshAtlas headAtlas;

	public MeshAtlas[] bodyAtlas;

	public MeshAtlas[] legsAtlas;

	public Transform playerWeaponRoot;

	public Transform player2WeaponRoot;

	[HideInInspector]
	public Vector3 defaultPosition;

	private Transform mTransform;

	private GameObject mGameObject;

	public Transform cachedTransform
	{
		get
		{
			if (mTransform == null)
			{
				mTransform = base.transform;
			}
			return mTransform;
		}
	}

	public GameObject cachedGameObject
	{
		get
		{
			if (mGameObject == null)
			{
				mGameObject = base.gameObject;
			}
			return mGameObject;
		}
	}

	public void SetSkin(UIAtlas atlas, string head, string body, string legs)
	{
		headAtlas.atlas = atlas;
		headAtlas.spriteName = "0-" + head;
		for (int i = 0; i < bodyAtlas.Length; i++)
		{
			bodyAtlas[i].atlas = atlas;
			bodyAtlas[i].spriteName = "1-" + body;
		}
		for (int j = 0; j < legsAtlas.Length; j++)
		{
			legsAtlas[j].atlas = atlas;
			legsAtlas[j].spriteName = "2-" + legs;
		}
	}

	public void Active(Vector3 f, Transform[] tr)
	{
		for (int i = 0; i < tr.Length; i++)
		{
			playerLimbs[i].position = tr[i].position;
			playerLimbs[i].rotation = tr[i].rotation;
			playerLimbs[i].isKinematic = false;
			playerLimbs[i].velocity = Vector3.zero;
			playerLimbs[i].AddForce(f * force);
		}
	}

	public void Deactive()
	{
		for (int i = 0; i < playerLimbs.Length; i++)
		{
			playerLimbs[i].isKinematic = true;
		}
		playerLimbs[0].position = defaultPosition;
	}
}
