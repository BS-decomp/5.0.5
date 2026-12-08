using System.Text;
using UnityEngine;

public class ConsoleCommands : MonoBehaviour
{
	public static float ragdollForce = 150f;

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		nConsole.AddCommand("quit", Quit);
		nConsole.AddCommand("max_fps", nValueType.Int, SetMaxFps);
		nConsole.AddCommand("leave_room", LeaveRoom);
		nConsole.AddCommand("ragdoll_force", nValueType.Float, RagdollForce);
		nConsole.AddCommand("show_toast", nValueType.String, ShowToast);
		nConsole.AddCommand("game_info", GameInfo);
	}

	private void Quit(string command, object value)
	{
		if (PhotonNetwork.inRoom)
		{
			PhotonNetwork.LeaveRoom();
		}
		Application.Quit();
	}

	private void SetMaxFps(string command, object value)
	{
		Application.targetFrameRate = Mathf.Clamp((int)value, 24, 60);
		MonoBehaviour.print("max_fps (24,60): " + (float)value);
	}

	private void LeaveRoom(string command, object value)
	{
		if (PhotonNetwork.inRoom)
		{
			PhotonNetwork.LeaveRoom();
		}
	}

	private void RagdollForce(string command, object value)
	{
		ragdollForce = Mathf.Clamp((float)value, 0f, 500f);
		MonoBehaviour.print("ragdoll_force (0,500): " + (float)value);
	}

	private void ShowToast(string command, object value)
	{
		UIToast.Show((string)value);
	}

	private void GameInfo(string command, object value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(VersionManager.bundleVersion);
		stringBuilder.AppendLine(VersionManager.bundleVersionCode.ToString());
		MonoBehaviour.print(stringBuilder.ToString());
	}
}
