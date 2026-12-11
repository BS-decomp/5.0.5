using UnityEngine;

public class Cloner : MonoBehaviour
{
	public GameObject obj;

	public int waitTime;

	public int Total;

	private float timer;

	private void Awake()
	{
		if (timer >= (float)waitTime)
		{
			for (int i = 0; i < Total; i++)
			{
				Object.Instantiate(obj);
			}
		}
		Object.Destroy(this);
	}

	private void Update()
	{
		timer += Time.deltaTime;
		if (timer > (float)waitTime)
		{
			for (int i = 0; i < Total; i++)
			{
				Object.Instantiate(obj);
			}
		}
		Object.Destroy(this);
	}
}
