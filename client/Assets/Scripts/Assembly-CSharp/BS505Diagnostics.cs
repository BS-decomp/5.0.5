using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

// BS505: diagnostics
// The in-game console (nConsole + ConsoleManager) used to appear only after the logo
// scene asked for it, and only when the player had switched it on in settings. A black
// screen therefore explained nothing. This component is created before the first scene
// loads, keeps itself alive, makes the console window visible from the first frame and
// copies every Unity log message (main thread, other threads, unhandled exceptions)
// into ConsoleManager.list and into a plain text file on the device.
public class BS505Diagnostics : MonoBehaviour
{
	public const string FileName = "bs505-diag.log";

	private struct Entry
	{
		public string message;

		public string stack;

		public LogType type;
	}

	private static readonly ConcurrentQueue<Entry> pending = new ConcurrentQueue<Entry>();

	private static readonly object fileLock = new object();

	private static BS505Diagnostics instance;

	private static string logPath;

	private static bool callbackBroken;

	private static int errorCount;

	private static int messageCount;

	private const int MaxDrainPerFrame = 300;

	private const long MaxFileBytes = 8L * 1024L * 1024L;

	public static string LogPath
	{
		get
		{
			return logPath;
		}
	}

	// BS505: diagnostics - the very first hook: runs before any scene is loaded, so even
	// an exception thrown while the boot scene starts is captured and drawn.
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
		Ensure();
	}

	// BS505: diagnostics - second net: if the object created before scene load did not
	// survive that load, it is recreated here and the console is reopened.
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void BootstrapAfterSceneLoad()
	{
		Ensure();
	}

	private static void Ensure()
	{
		try
		{
			if (instance == null)
			{
				GameObject gameObject = new GameObject("BS505Diagnostics");
				gameObject.AddComponent<BS505Diagnostics>();
			}
			nConsole.Init();
			nConsole.SetVisible(true);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[BS505] diag bootstrap failed: " + ex);
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		WriteHeader();
		// BS505: diagnostics - logMessageReceivedThreaded also reports main thread logs,
		// so one subscription is enough and nothing is captured twice.
		Application.logMessageReceivedThreaded += OnLogMessage;
		StartCoroutine(WatchScenes());
		StartCoroutine(LogActiveSceneAfterStart());
		UnityEngine.Debug.Log("[BS505] diagnostics active, console visible, log file: " + logPath);
	}

	// BS505: diagnostics - the project ships its own UnityEngine.SceneManagement.SceneManager
	// shim without sceneLoaded/GetActiveScene, so scene changes are polled instead. The name
	// is decrypted with the same key LevelManager uses (Utils.test), falling back to the raw
	// encrypted name while the key is not set yet.
	private static string CurrentSceneName()
	{
		try
		{
			string raw = Application.loadedLevelName;
			if (string.IsNullOrEmpty(raw) || string.IsNullOrEmpty(Utils.test))
			{
				return raw;
			}
			return Utils.XOR(raw.Replace("#", "/"), Utils.test, false);
		}
		catch (Exception)
		{
			return "?";
		}
	}

	private static int CurrentSceneIndex()
	{
		try
		{
			return Application.loadedLevel;
		}
		catch (Exception)
		{
			return -1;
		}
	}

	private System.Collections.IEnumerator WatchScenes()
	{
		string last = null;
		while (true)
		{
			string name = CurrentSceneName();
			if (!string.IsNullOrEmpty(name) && name != last)
			{
				last = name;
				UnityEngine.Debug.Log("[BS505] scene loaded: " + name + " buildIndex=" + CurrentSceneIndex());
			}
			yield return new WaitForSecondsRealtime(0.5f);
		}
	}

	private System.Collections.IEnumerator LogActiveSceneAfterStart()
	{
		yield return new WaitForSecondsRealtime(2f);
		UnityEngine.Debug.Log("[BS505] active scene after 2s: " + CurrentSceneName() + " buildIndex=" + CurrentSceneIndex());
	}

	private void OnDestroy()
	{
		Application.logMessageReceivedThreaded -= OnLogMessage;
	}

	private void OnLogMessage(string message, string stackTrace, LogType type)
	{
		// BS505: diagnostics - may be called from any thread: queue the line and append it
		// to the file here, the GUI list is only touched from Update on the main thread.
		Entry entry;
		entry.message = message;
		entry.stack = stackTrace;
		entry.type = type;
		pending.Enqueue(entry);
		Interlocked.Increment(ref messageCount);
		if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
		{
			Interlocked.Increment(ref errorCount);
		}
		AppendToFile(entry);
	}

	private void Update()
	{
		if (pending.IsEmpty)
		{
			return;
		}
		int num = 0;
		Entry entry;
		while (num < MaxDrainPerFrame && pending.TryDequeue(out entry))
		{
			num++;
			try
			{
				ConsoleManager.AddMessage(entry.message, entry.stack, entry.type);
			}
			catch (Exception ex)
			{
				if (!callbackBroken)
				{
					callbackBroken = true;
					UnityEngine.Debug.LogError("[BS505] cannot push log lines into the console: " + ex.Message);
				}
			}
		}
	}

	private void OnGUI()
	{
		if (nConsole.IsReady)
		{
			return;
		}
		// BS505: diagnostics - only used when the console window itself failed to appear,
		// so a black screen still says something instead of being silent.
		try
		{
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
			gUIStyle.fontSize = Mathf.Max(16, Screen.width / 24);
			gUIStyle.normal.textColor = Color.white;
			gUIStyle.wordWrap = true;
			string text = "BS505 diag: errors=" + errorCount + " lines=" + messageCount + "\nfile: " + logPath;
			GUI.Label(new Rect(20f, 20f, (float)Screen.width - 40f, (float)Screen.height), text, gUIStyle);
		}
		catch (Exception)
		{
		}
	}

	private static void WriteHeader()
	{
		try
		{
			logPath = Path.Combine(Application.persistentDataPath, FileName);
			string directoryName = Path.GetDirectoryName(logPath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("=== BS505 diagnostics ===");
			stringBuilder.AppendLine("started : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			stringBuilder.AppendLine("version : " + Application.version + " (" + Application.unityVersion + ")");
			stringBuilder.AppendLine("device  : " + SystemInfo.deviceModel + " / " + SystemInfo.operatingSystem);
			stringBuilder.AppendLine("gfx     : " + SystemInfo.graphicsDeviceType + " / " + SystemInfo.graphicsDeviceVersion);
			stringBuilder.AppendLine("path    : " + logPath);
			stringBuilder.AppendLine();
			lock (fileLock)
			{
				File.AppendAllText(logPath, stringBuilder.ToString(), Encoding.UTF8);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void AppendToFile(Entry entry)
	{
		try
		{
			lock (fileLock)
			{
				if (string.IsNullOrEmpty(logPath))
				{
					return;
				}
				FileInfo fileInfo = new FileInfo(logPath);
				// BS505: diagnostics - hard cap instead of rotation, the file must never grow
				// until the device runs out of space.
				if (fileInfo.Exists && fileInfo.Length > MaxFileBytes)
				{
					File.WriteAllText(logPath, "=== BS505 diag truncated " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===\n");
				}
				File.AppendAllText(logPath, Format(entry), Encoding.UTF8);
			}
		}
		catch (Exception)
		{
		}
	}

	private static string Format(Entry entry)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append('[').Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
		stringBuilder.Append("][").Append(entry.type);
		stringBuilder.Append("][T").Append(Thread.CurrentThread.ManagedThreadId).Append("] ");
		stringBuilder.AppendLine(entry.message);
		if (!string.IsNullOrEmpty(entry.stack) && (entry.type == LogType.Exception || entry.type == LogType.Error || entry.type == LogType.Assert))
		{
			stringBuilder.AppendLine(entry.stack);
		}
		return stringBuilder.ToString();
	}
}
