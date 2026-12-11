using System;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
	public enum CameraType
	{
		None = 0,
		Dead = 1,
		Static = 2,
		Spectate = 3,
		Fly = 4,
		ThirdPerson = 5
	}

	[Serializable]
	public class SpectateClass
	{
		public float distance;

		public float distanceMin = 0.5f;

		public float distanceMax = 3f;

		public float speedRotation = 2.5f;

		public int selectPoint;

		public Transform point;

		public Vector2 value;

		public Quaternion rotation;

		public Vector3 position;

		public Ray ray = default(Ray);

		public RaycastHit raycastHit;
	}

	[Serializable]
	public class ThirdPersonClass
	{
		public float distance;

		public float distanceMin = 0.5f;

		public float distanceMax = 3f;

		public float speedRotation = 2.5f;

		public Transform point;

		public Vector3 pivot = new Vector3(0f, 1.5f, 0f);

		public Vector2 value;
	}

	[Serializable]
	public class FlyClass
	{
		public Vector2 move;

		public float speedMove = 2.5f;

		public Vector2 look;

		public float speedLook = 2.5f;
	}

	public CameraType SelectCameraType;

	public Camera cachedCamera;

	private Rigidbody cachedRigidbody;

	private Transform cachedTransform;

	public static List<PlayerSkin> players = new List<PlayerSkin>();

	public SpectateClass spectate;

	public ThirdPersonClass thirdPerson;

	public FlyClass fly;

	public static bool isTeamCamera;

	private static CameraManager instance;

	private void Awake()
	{
		instance = this;
		cachedRigidbody = cachedCamera.GetComponent<Rigidbody>();
		cachedTransform = cachedCamera.transform;
	}

	private void OnEnable()
	{
		InputManager.GetButtonDownEvent += GetButtonDown;
		InputManager.GetAxisEvent += GetAxis;
	}

	private void OnDisable()
	{
		InputManager.GetButtonDownEvent -= GetButtonDown;
		InputManager.GetAxisEvent -= GetAxis;
	}

	private void GetButtonDown(string name)
	{
		if (name == "Fire" && SelectCameraType == CameraType.Spectate)
		{
			UpdateSelectPlayers();
		}
	}

	private void GetAxis(string name, float value)
	{
		switch (name)
		{
		case "Mouse X":
			switch (SelectCameraType)
			{
			case CameraType.Spectate:
				spectate.value.x += value * spectate.speedRotation * spectate.distance;
				break;
			case CameraType.ThirdPerson:
				thirdPerson.value.x += value * thirdPerson.speedRotation * thirdPerson.distance;
				break;
			case CameraType.Fly:
				fly.look.x += value * fly.speedLook;
				break;
			}
			break;
		case "Mouse Y":
			switch (SelectCameraType)
			{
			case CameraType.Spectate:
				spectate.value.y -= value * spectate.speedRotation;
				break;
			case CameraType.ThirdPerson:
				thirdPerson.value.y -= value * thirdPerson.speedRotation;
				break;
			case CameraType.Fly:
				fly.look.y += value * fly.speedLook;
				fly.look.y = Mathf.Clamp(fly.look.y, -90f, 90f);
				break;
			}
			break;
		case "Horizontal":
		{
			CameraType selectCameraType = SelectCameraType;
			if (selectCameraType == CameraType.Fly)
			{
				fly.move.x = value;
			}
			break;
		}
		case "Vertical":
		{
			CameraType selectCameraType = SelectCameraType;
			if (selectCameraType == CameraType.Fly)
			{
				fly.move.y = value;
			}
			break;
		}
		}
	}

	public static void ActiveDeadCamera(Vector3 position, Vector3 rotation, Vector3 force)
	{
		DeactiveAll();
		instance.SelectCameraType = CameraType.Dead;
		instance.cachedTransform.gameObject.SetActive(true);
		instance.cachedCamera.GetComponent<Collider>().isTrigger = false;
		instance.cachedRigidbody.isKinematic = false;
		instance.cachedTransform.position = position;
		instance.cachedTransform.eulerAngles = rotation;
		instance.cachedRigidbody.velocity = Vector3.zero;
		instance.cachedRigidbody.AddForce(force);
		instance.cachedRigidbody.AddRelativeForce(force);
		LODObject.Target = instance.cachedTransform;
		SkyboxManager.GetCameraParent().localEulerAngles = Vector3.zero;
	}

	public static void DeactiveDeadCamera()
	{
		if (instance.SelectCameraType == CameraType.Dead)
		{
			instance.SelectCameraType = CameraType.None;
			instance.cachedRigidbody.isKinematic = true;
			instance.cachedCamera.GetComponent<Collider>().isTrigger = true;
			instance.cachedTransform.gameObject.SetActive(false);
		}
	}

	public static void ActiveSpectateCamera()
	{
		DeactiveAll();
		instance.SelectCameraType = CameraType.Spectate;
		instance.cachedTransform.gameObject.SetActive(true);
		instance.UpdateSelectPlayers();
		LODObject.Target = instance.cachedTransform;
		SkyboxManager.GetCameraParent().localEulerAngles = Vector3.zero;
	}

	public static void DeactiveSpectateCamera()
	{
		if (instance.SelectCameraType == CameraType.Spectate)
		{
			instance.SelectCameraType = CameraType.None;
			instance.cachedTransform.gameObject.SetActive(false);
		}
	}

	public static void ActiveStaticCamera()
	{
		DeactiveAll();
		instance.SelectCameraType = CameraType.Static;
		instance.cachedTransform.gameObject.SetActive(true);
		Transform transform = GameObject.FindGameObjectWithTag("StaticPoint").transform;
		instance.cachedTransform.position = transform.position;
		instance.cachedTransform.rotation = transform.rotation;
		LODObject.Target = instance.cachedTransform;
		SkyboxManager.GetCameraParent().localEulerAngles = Vector3.zero;
	}

	public static void DeactiveStaticCamera()
	{
		if (instance.SelectCameraType == CameraType.Static)
		{
			instance.SelectCameraType = CameraType.None;
			instance.cachedTransform.gameObject.SetActive(false);
		}
	}

	public static void ActiveFlyCamera(Vector3 position, Vector3 rotation)
	{
		DeactiveAll();
		instance.SelectCameraType = CameraType.Fly;
		instance.cachedTransform.gameObject.SetActive(true);
		instance.cachedCamera.GetComponent<Collider>().isTrigger = false;
		instance.cachedRigidbody.isKinematic = true;
		instance.cachedTransform.position = position;
		instance.cachedTransform.eulerAngles = rotation;
		LODObject.Target = instance.cachedTransform;
		SkyboxManager.GetCameraParent().localEulerAngles = Vector3.zero;
	}

	public static void DeactiveFlyCamera()
	{
		if (instance.SelectCameraType == CameraType.Fly)
		{
			instance.SelectCameraType = CameraType.None;
			instance.cachedRigidbody.isKinematic = true;
			instance.cachedCamera.GetComponent<Collider>().isTrigger = true;
			instance.cachedTransform.gameObject.SetActive(false);
		}
	}

	public static void ActiveThirdPersonCamera()
	{
		DeactiveAll();
		instance.SelectCameraType = CameraType.ThirdPerson;
		instance.cachedTransform.gameObject.SetActive(true);
		PlayerInput.instance.PlayerCamera.gameObject.SetActive(false);
		instance.thirdPerson.point = PlayerInput.instance.PlayerTransform;
		LODObject.Target = instance.cachedTransform;
		SkyboxManager.GetCameraParent().localEulerAngles = Vector3.zero;
	}

	public static void DeactiveThirdPersonCamera()
	{
		if (instance.SelectCameraType == CameraType.ThirdPerson)
		{
			instance.SelectCameraType = CameraType.None;
			instance.cachedTransform.gameObject.SetActive(false);
			PlayerInput.instance.PlayerCamera.gameObject.SetActive(true);
		}
	}

	public static void DeactiveAll()
	{
		DeactiveDeadCamera();
		DeactiveSpectateCamera();
		DeactiveStaticCamera();
		DeactiveFlyCamera();
		DeactiveThirdPersonCamera();
	}

	public static Transform GetActiveCamera()
	{
		if (instance.SelectCameraType == CameraType.None)
		{
			if (PlayerInput.instance == null)
			{
				return null;
			}
			return PlayerInput.instance.FPCamera.Transform;
		}
		return instance.cachedTransform;
	}

	private void UpdateSelectPlayers()
	{
		players.RemoveAll((PlayerSkin item) => item == null);
		if (isTeamCamera)
		{
			List<PlayerSkin> list = new List<PlayerSkin>();
			for (int num = 0; num < players.Count; num++)
			{
				Team playerTeam = PlayerInput.instance.PlayerTeam;
				if (players[num].PlayerTeam == playerTeam)
				{
					list.Add(players[num]);
				}
			}
			spectate.selectPoint++;
			if (spectate.selectPoint > list.Count - 1)
			{
				spectate.selectPoint = 0;
			}
			if (list.Count != 0)
			{
				spectate.point = list[spectate.selectPoint].PlayerSpectatePoint;
			}
			else
			{
				ActiveStaticCamera();
			}
		}
		else
		{
			spectate.selectPoint++;
			if (spectate.selectPoint > players.Count - 1)
			{
				spectate.selectPoint = 0;
			}
			if (players.Count != 0)
			{
				spectate.point = players[spectate.selectPoint].PlayerSpectatePoint;
			}
			else
			{
				ActiveStaticCamera();
			}
		}
	}

	private void LateUpdate()
	{
		switch (SelectCameraType)
		{
		case CameraType.Spectate:
			UpdateSpectate();
			break;
		case CameraType.ThirdPerson:
			UpdateThirdPerson();
			break;
		case CameraType.Fly:
			cachedTransform.localRotation = Quaternion.AngleAxis(fly.look.x, Vector3.up);
			cachedTransform.localRotation *= Quaternion.AngleAxis(fly.look.y, Vector3.left);
			cachedTransform.position += cachedTransform.forward * fly.move.y * fly.speedMove;
			cachedTransform.position += cachedTransform.right * fly.move.x * fly.speedMove;
			break;
		}
		if (SelectCameraType != CameraType.Fly)
		{
		}
	}

	private void UpdateSpectate()
	{
		if (!(spectate.point == null))
		{
			spectate.distance = spectate.distanceMax;
			spectate.value.y = ClampAngle(spectate.value.y, -20f, 80f);
			spectate.rotation = Quaternion.Euler(spectate.value.y, spectate.value.x, 0f);
			spectate.ray.origin = spectate.point.position;
			spectate.ray.direction = (cachedTransform.position - spectate.point.position).normalized;
			if (Physics.SphereCast(spectate.ray.origin, 0.25f, spectate.ray.direction, out spectate.raycastHit, spectate.distance))
			{
				spectate.distance = Mathf.Clamp(spectate.raycastHit.distance, spectate.distanceMin, spectate.distanceMax);
			}
			Vector3 vector = new Vector3(0f, 0f, 0f - spectate.distance);
			spectate.position = spectate.rotation * vector + spectate.point.position;
			cachedTransform.position = spectate.position;
			cachedTransform.rotation = spectate.rotation;
			SkyboxManager.GetCamera().rotation = spectate.rotation;
		}
	}

	private void UpdateThirdPerson()
	{
		thirdPerson.distance = thirdPerson.distanceMax;
		thirdPerson.value.y = ClampAngle(thirdPerson.value.y, -20f, 80f);
		Quaternion quaternion = Quaternion.Euler(thirdPerson.value.y, thirdPerson.value.x, 0f);
		Vector3 vector = cachedTransform.position - (thirdPerson.point.position + thirdPerson.pivot);
		Ray ray = new Ray(thirdPerson.point.position, vector.normalized);
		RaycastHit hitInfo;
		if (Physics.SphereCast(ray.origin, 0.5f, ray.direction, out hitInfo, thirdPerson.distance))
		{
			thirdPerson.distance = Mathf.Clamp(hitInfo.distance, thirdPerson.distanceMin, thirdPerson.distanceMax);
		}
		Vector3 vector2 = new Vector3(0f, 0f, 0f - thirdPerson.distance);
		Vector3 position = quaternion * vector2 + thirdPerson.point.position + thirdPerson.pivot;
		cachedRigidbody.rotation = quaternion;
		cachedRigidbody.position = position;
		PlayerInput.instance.PlayerTransform.localEulerAngles = new Vector3(0f, thirdPerson.value.x, 0f);
	}

	private float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
