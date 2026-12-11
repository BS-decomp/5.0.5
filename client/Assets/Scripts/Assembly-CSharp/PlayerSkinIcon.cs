using UnityEngine;

public class PlayerSkinIcon : MonoBehaviour
{
	public MeshEditor meshEditor;

	private bool visible;

	public void SetIcon(Material mat)
	{
		meshEditor.cachedGameObject.SetActive(true);
		meshEditor.meshRenderer.material = mat;
	}

	public void Deactive()
	{
		meshEditor.cachedGameObject.SetActive(false);
	}

	private void Update()
	{
		if (visible)
		{
			meshEditor.cachedTransform.LookAt(CameraManager.GetActiveCamera().position);
		}
	}

	private void OnBecameVisible()
	{
		visible = true;
	}

	private void OnBecameInvisible()
	{
		visible = false;
	}
}
