using System;
using System.Collections;
using System.Collections.Generic;
using U3D;
using U3D.Threading;
using U3D.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardTest : MonoBehaviour
{
	private const int queryLimit = 10;

	private const int secondsDelay = 1;

	private const int nbOfRegistersTotal = 303;

	public Text text;

	private bool m_executing;

	private bool m_stopProcessing;

	private int m_currentOffset;

	private int m_currentLimit;

	public void Start()
	{
		Dispatcher.Initialize();
	}

	private void CleanLog()
	{
		lock (text)
		{
			text.text = string.Empty;
		}
	}

	private void WriteLog(string fmt, params object[] pars)
	{
		lock (text)
		{
			text.text += string.Format("{0}\t\t{1}\n", DateTime.Now, string.Format(fmt, pars));
		}
	}

	public void Execute(Button sender)
	{
		Image senderImage = sender.GetComponent<Image>();
		Text senderText = sender.GetComponentInChildren<Text>();
		if (m_executing)
		{
			m_stopProcessing = true;
		}
		else
		{
			if (m_stopProcessing)
			{
				return;
			}
			m_executing = true;
			m_stopProcessing = false;
			CleanLog();
			senderImage.color = Color.red;
			senderText.text = "Stop";
			GetCompleteLeaderboard((int pos, string name) =>
			{
				WriteLog("{0} - {1}", pos, name);
			}).ContinueInMainThreadWith((Task t) =>
			{
				senderImage.color = Color.white;
				senderText.text = "Run leaderboard tests";
				m_executing = false;
				if (t.IsFaulted)
				{
					Exception ex = t.Exception.InnerExceptions[0];
					while (ex is U3D.AggregateException)
					{
						ex = ((U3D.AggregateException)ex).InnerExceptions[0];
					}
					WriteLog("--- Error getting leaderboard {0}", ex.Message);
				}
				else
				{
					WriteLog("--- Finished getting leaderboard");
				}
			});
		}
	}

	private Task GetCompleteLeaderboard(Action<int, string> intermediateResult)
	{
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
		GetCompleteLeaderboardAux(0, taskCompletionSource, intermediateResult);
		return taskCompletionSource.Task;
	}

	private void GetCompleteLeaderboardAux(int offset, TaskCompletionSource<bool> tcs, Action<int, string> intermediateResult)
	{
		if (m_stopProcessing)
		{
			m_stopProcessing = false;
			tcs.SetError(new Exception("User cancelled"));
		}
		else
		{
			StartCoroutine(ConnectToAPI(offset, tcs, intermediateResult));
		}
	}

	private IEnumerator ConnectToAPI(int offset, TaskCompletionSource<bool> tcs, Action<int, string> intermediateResult)
	{
		yield return StartCoroutine(YOUR_FAVORITE_API_GetLeaderBoardUsingWWW(offset, 10));
		SortedList<int, string> result = YOUR_FAVORITE_API_GetResultsFromCall();
		if (result == null)
		{
			tcs.SetError(new Exception("API returns NULL"));
		}
		foreach (int k in result.Keys)
		{
			intermediateResult(k, result[k]);
		}
		if (result.Count == 10)
		{
			GetCompleteLeaderboardAux(offset + 10, tcs, intermediateResult);
		}
		else
		{
			tcs.SetResult(true);
		}
	}

	private IEnumerator YOUR_FAVORITE_API_GetLeaderBoardUsingWWW(int offset, int limit)
	{
		m_currentOffset = -1;
		yield return new WaitForSeconds(1f);
		m_currentOffset = offset;
		m_currentLimit = limit;
	}

	private SortedList<int, string> YOUR_FAVORITE_API_GetResultsFromCall()
	{
		SortedList<int, string> sortedList = new SortedList<int, string>();
		for (int i = 0; i < m_currentLimit; i++)
		{
			int num = m_currentOffset + i;
			if (num > 303)
			{
				break;
			}
			sortedList.Add(num, "Player " + UnityEngine.Random.Range(0, 303));
		}
		return sortedList;
	}
}
