using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
	[Serializable]
	public class SoundGameMode
	{
		public GameMode mode;

		public SoundData[] sounds;
	}

	[Serializable]
	public class SoundData
	{
		public string name;

		public AudioClip[] clips;

		public AudioClip clip
		{
			get
			{
				return clips[UnityEngine.Random.Range(0, clips.Length)];
			}
		}
	}

	public SoundGameMode[] soundsMode;

	private SoundGameMode selectSoundsMode;

	private AudioSource cachedAudioSource;

	private static SoundManager instance;

	private void Awake()
	{
		instance = this;
		cachedAudioSource = base.GetComponent<AudioSource>();
	}

	private void Start()
	{
		GameMode gameMode = PhotonNetwork.room.GetGameMode();
		for (int i = 0; i < soundsMode.Length; i++)
		{
			if (soundsMode[i].mode != gameMode)
			{
				for (int j = 0; j < soundsMode[i].sounds.Length; j++)
				{
					for (int k = 0; k < soundsMode[i].sounds[j].clips.Length; k++)
					{
						Resources.UnloadAsset(soundsMode[i].sounds[j].clips[k]);
					}
				}
			}
			else
			{
				selectSoundsMode = soundsMode[i];
			}
		}
	}

	public static void Play(string name)
	{
		if (instance.selectSoundsMode == null)
		{
			Debug.LogWarning("Select Sounds == null");
			return;
		}
		for (int i = 0; i < instance.selectSoundsMode.sounds.Length; i++)
		{
			if (instance.selectSoundsMode.sounds[i].name == name)
			{
				instance.cachedAudioSource.clip = instance.selectSoundsMode.sounds[i].clip;
				instance.cachedAudioSource.Play();
			}
		}
	}
}
