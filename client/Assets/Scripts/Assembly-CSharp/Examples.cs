using System;
using System.Collections.Generic;
using System.Threading;
using U3D.Threading;
using U3D.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class Examples : MonoBehaviour
{
	public Text log;

	private Button[] m_buttons;

	private System.Random m_rnd = new System.Random();

	private Task m_taskToAbort;

	private int m_finishedTasksCounter;

	private void Start()
	{
		Dispatcher.Initialize();
		m_buttons = UnityEngine.Object.FindObjectsOfType<Button>();
	}

	private void EnableButtons()
	{
		Button[] buttons = m_buttons;
		foreach (Button button in buttons)
		{
			button.interactable = true;
		}
	}

	private void DisableButtons()
	{
		Button[] buttons = m_buttons;
		foreach (Button button in buttons)
		{
			button.interactable = false;
		}
	}

	private void MockUpSomeDelay()
	{
		Thread.Sleep(1000 * (m_rnd.Next(4) + 1));
	}

	private void CheckTaskExecution(Task t)
	{
		if (t.IsFaulted)
		{
			Text text = log;
			string text2 = text.text;
			text.text = string.Concat(text2, "<color=#550000>Error executing task: ", t.Exception, "</color>\n");
		}
		else
		{
			log.text += "<color=#005500>Tasks executed successfully</color>\n";
		}
		EnableButtons();
	}

	public void DispatchToMainThread()
	{
		DisableButtons();
		log.text += "<b>***** DispatchToMainThread()</b>\n";
		Task.Run(() =>
		{
			Task.RunInMainThread(() =>
			{
				log.text += "Testing in main thread\n";
			});
		}).ContinueInMainThreadWith(CheckTaskExecution);
		EnableButtons();
	}

	public void CreateThread()
	{
		DisableButtons();
		log.text += "<b>***** CreateThread()</b>\n";
		Task.Run(() =>
		{
			MockUpSomeDelay();
		}).ContinueInMainThreadWith(CheckTaskExecution);
	}

	public void CreateThreadReturningValue()
	{
		DisableButtons();
		log.text += "<b>***** CreateThreadReturningValue()</b>\n";
		Task<int>.Run(() =>
		{
			int num = m_rnd.Next(1000);
			Debug.Log("Random data: " + num);
			return num;
		}).ContinueInMainThreadWith((Task<int> t) =>
		{
			Text text = log;
			string text2 = text.text;
			text.text = text2 + "Result: " + t.Result + "\n";
			CheckTaskExecution(t);
		});
	}

	public void CreateAbortableThread(Button b)
	{
		DisableButtons();
		b.interactable = true;
		if (m_taskToAbort == null)
		{
			b.GetComponentInChildren<Text>().text = "Cancel";
			log.text += "<b>***** CreateAbortableThread()</b>\n";
			m_taskToAbort = Task.Run(() =>
			{
				try
				{
					Debug.Log("0/3");
					MockUpSomeDelay();
					Debug.Log("1/3");
					MockUpSomeDelay();
					Debug.Log("2/3");
					MockUpSomeDelay();
					Debug.Log("3/3");
					Debug.Log("Thread finished without being aborted");
				}
				catch (ThreadAbortException ex)
				{
					Debug.Log("Thread was aborted before finishing");
					throw ex;
				}
			});
			m_taskToAbort.ContinueInMainThreadWith((Task t) =>
			{
				if (t.IsAborted)
				{
					log.text += "Thread was aborted before finishing\n";
				}
				else
				{
					log.text += "Thread finished without being aborted\n";
				}
				CheckTaskExecution(t);
				m_taskToAbort = null;
				b.GetComponentInChildren<Text>().text = "Create abortable thread";
			});
		}
		else
		{
			m_taskToAbort.AbortThread();
		}
	}

	public void WaitForThread()
	{
		DisableButtons();
		log.text += "<b>***** WaitForThread()</b>\n";
		Task.Run(() =>
		{
			Task task = Task.Run(() =>
			{
				MockUpSomeDelay();
				Debug.Log("Task is finished, parent thread will be unblocked");
			});
			Debug.Log("Will wait for task");
			task.Wait();
			Debug.Log("Task finished execution");
		}).ContinueInMainThreadWith(CheckTaskExecution);
	}

	private Task CreateTask(int total)
	{
		return Task.Run(() =>
		{
			MockUpSomeDelay();
			lock (this)
			{
				m_finishedTasksCounter++;
			}
			Debug.Log("Task " + m_finishedTasksCounter + "/" + total + " finished");
		});
	}

	public void WhenAll()
	{
		DisableButtons();
		log.text += "<b>***** WhenAll()</b>\n";
		List<Task> list = new List<Task>();
		m_finishedTasksCounter = 0;
		int num = m_rnd.Next(4) + 6;
		for (int i = 0; i < num; i++)
		{
			Task item = CreateTask(num);
			list.Add(item);
		}
		Task.WhenAll(list).ContinueInMainThreadWith(CheckTaskExecution);
	}

	public void WhenAny()
	{
		DisableButtons();
		log.text += "<b>***** WhenAny()</b>\n";
		List<Task> list = new List<Task>();
		m_finishedTasksCounter = 0;
		int num = m_rnd.Next(4) + 10;
		for (int i = 0; i < num; i++)
		{
			Task item = CreateTask(num);
			list.Add(item);
		}
		Task.WhenAny(list).ContinueInMainThreadWith((Task t) =>
		{
			t.AbortThread();
			CheckTaskExecution(t);
		});
	}

	public void WrongLoopUsage()
	{
		DisableButtons();
		log.text += "<b>***** WrongLoopUsage()</b>\n";
		List<Task> list = new List<Task>();
		int i;
		for (i = 0; i < 10; i++)
		{
			list.Add(Task.RunInMainThread(() =>
			{
				Text text = log;
				text.text = text.text + i + "\n";
			}));
		}
		Task.WhenAll(list).ContinueInMainThreadWith(CheckTaskExecution);
	}

	public void RightLoopUsage()
	{
		DisableButtons();
		log.text += "<b>***** RightLoopUsage()</b>\n";
		List<Task> list = new List<Task>();
		for (int i = 0; i < 10; i++)
		{
			int value = i;
			list.Add(Task.RunInMainThread(() =>
			{
				Text text = log;
				text.text = text.text + value + "\n";
			}));
		}
		Task.WhenAll(list).ContinueInMainThreadWith(CheckTaskExecution);
	}

	public void AdvancedTaskControl()
	{
		DisableButtons();
		log.text += "<b>***** AdvancedTaskControl()</b>\n";
		AdvancedTask().ContinueInMainThreadWith(CheckTaskExecution);
	}

	private Task AdvancedTask()
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		Task.Run(() =>
		{
			ComplicatedThreadSchema(tcs);
		});
		return tcs.Task;
	}

	private void ComplicatedThreadSchema(TaskCompletionSource<bool> tcs)
	{
		if (m_rnd.Next(10) == 0)
		{
			Debug.Log("Thread schema finished");
			tcs.SetResult(true);
			return;
		}
		Debug.Log("Thread schema continues...");
		Task.Run(() =>
		{
			ComplicatedThreadSchema(tcs);
		});
	}
}
