using DG.Tweening;
using UnityEngine;

public class BombAudio : MonoBehaviour
{
	public AudioSource BombAudioSource;

	public AudioClip BombAudioClip;

	public Light BombLight;

	private int BombAudioID;

	private float BombTime;

	private int BombCount;

	private void OnEnable()
	{
		if (BombManager.BombPlaced)
		{
			BombLight.intensity = (int)nValue.int0;
			BombLight.DOIntensity((int)nValue.int8, nValue.float07).SetLoops(-(int)nValue.int1, LoopType.Yoyo);
		}
	}

	private void OnDisable()
	{
		BombLight.DOKill();
	}

	public void Play(float time)
	{
		BombTime = time;
	}

	public void Boom()
	{
		Stop();
	}

	public void Stop()
	{
		BombCount = nValue.int0;
		BombTime = -(int)nValue.int1;
		TimerManager.Cancel(BombAudioID);
		BombAudioID = nValue.int0;
	}

	private void Update()
	{
		if (BombTime > (float)nValue.float08)
		{
			if (BombTime > (float)(int)nValue.int20 && BombTime < (float)(int)nValue.int35 && BombCount != (int)nValue.int1)
			{
				BombCount = nValue.int1;
				TimerManager.Cancel(BombAudioID);
				BombAudioID = TimerManager.In((int)nValue.int0, -(int)nValue.int1, (int)nValue.int1, () =>
				{
					BombAudioSource.PlayOneShot(BombAudioClip);
				});
			}
			else if (BombTime > (float)(int)nValue.int10 && BombTime < (float)(int)nValue.int20 && BombCount != (int)nValue.int2)
			{
				BombCount = nValue.int2;
				TimerManager.Cancel(BombAudioID);
				BombAudioID = TimerManager.In((int)nValue.int0, -(int)nValue.int1, nValue.float05, () =>
				{
					BombAudioSource.PlayOneShot(BombAudioClip);
				});
			}
			else if (BombTime > (float)(int)nValue.int0 && BombTime < (float)(int)nValue.int10 && BombCount != (int)nValue.int3)
			{
				BombCount = nValue.int3;
				TimerManager.Cancel(BombAudioID);
				BombAudioID = TimerManager.In((int)nValue.int0, -(int)nValue.int1, nValue.float025, () =>
				{
					BombAudioSource.PlayOneShot(BombAudioClip);
				});
			}
			BombTime -= Time.deltaTime;
		}
		else if (BombCount != (int)nValue.int0)
		{
			BombCount = nValue.int0;
			BombTime = -(int)nValue.int1;
			TimerManager.Cancel(BombAudioID);
			BombAudioID = nValue.int0;
		}
	}
}
