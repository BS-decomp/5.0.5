using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ConsoleManager : MonoBehaviour
{
	public static Action<string, string, LogType> LogCallback;

	public static List<string> list = new List<string>();

	// BS505: diagnostics - single entry point for log lines. Application.RegisterLogCallback
	// is deprecated and would add every message twice, so registration now lives in
	// BS505Diagnostics; this method only formats and stores what it is given.
	public static void AddMessage(string message, string stackTrace, LogType type)
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (type)
		{
		case LogType.Assert:
			stringBuilder.AppendLine("<color=red>Assert:</color> " + message);
			break;
		case LogType.Exception:
			stringBuilder.AppendLine("<color=red>Exception:</color> " + message);
			break;
		case LogType.Error:
			stringBuilder.AppendLine("<color=red>Error:</color> " + message);
			break;
		case LogType.Warning:
			stringBuilder.AppendLine("<color=yellow>Warning:</color> " + message);
			break;
		case LogType.Log:
			stringBuilder.AppendLine("<color=grey>Log:</color> " + message);
			break;
		}
		stringBuilder.Append("<color=grey>" + stackTrace + "</color>");
		list.Add(stringBuilder.ToString());
		// BS505: diagnostics - a long session must not turn this list into a leak.
		if (list.Count > 400)
		{
			list.RemoveRange(0, list.Count - 400);
		}
		if (LogCallback != null)
		{
			try
			{
				LogCallback(message, stackTrace, type);
			}
			catch (Exception)
			{
				// BS505: diagnostics - a broken subscriber must not stop log capture, and
				// logging from here would re-enter this method forever.
			}
		}
	}

	public static void Log(string message)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<color=grey>Log:</color> " + message);
		list.Add(stringBuilder.ToString());
	}

	public static void LogWarning(string message)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<color=yellow>Warning:</color> " + message);
		list.Add(stringBuilder.ToString());
	}

	public static void LogError(string message)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<color=red>Error:</color> " + message);
		list.Add(stringBuilder.ToString());
	}

	public static void SetActive(bool active)
	{
		if (active)
		{
			nConsole.Init();
		}
		else
		{
			nConsole.Destroy();
		}
	}
}
