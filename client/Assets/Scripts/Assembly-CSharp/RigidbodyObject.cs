using Beebyte.Obfuscator;
using Photon;
using UnityEngine;

public class RigidbodyObject : PunBehaviour
{
	public Rigidbody mRigidbody;

	public float maxDistance = 1f;

	public float force = 200f;

	private Transform mTransform;

	private Vector3 mPosition;

	private PhotonPlayer LastContactPlayer;

	private void Awake()
	{
		PhotonClassesManager.Add(this);
		mTransform = base.transform;
	}

	[SkipRename]
	public void Force(Vector3 force)
	{
		base.photonView.RPC("PhotonForce", PhotonTargets.All, force, PhotonNetwork.player);
	}

	[SkipRename]
	public void Force(Vector3 force, PhotonPlayer player)
	{
		base.photonView.RPC("PhotonForce", PhotonTargets.All, force, player);
	}

	[PunRPC]
	private void PhotonForce(Vector3 force, PhotonPlayer player, PhotonMessageInfo info)
	{
		if (info.timestamp + 0.6000000238418579 > PhotonNetwork.time)
		{
			LastContactPlayer = player;
			mRigidbody.AddForce(force);
		}
	}

	[SkipRename]
	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(mRigidbody.position);
		}
		else
		{
			mPosition = (Vector3)stream.ReceiveNext();
		}
	}

	private void FixedUpdate()
	{
		if (!PhotonNetwork.isMasterClient && Vector3.Distance(mTransform.position, mPosition) > maxDistance)
		{
			mRigidbody.AddForceAtPosition((mPosition - mTransform.position) * force, mPosition);
		}
	}

	public PhotonPlayer GetLastContactPlayer()
	{
		return LastContactPlayer;
	}
}
