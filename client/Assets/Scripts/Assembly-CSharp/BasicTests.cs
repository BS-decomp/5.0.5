using System;
using System.Threading;
using U3D;
using U3D.Threading;
using U3D.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class BasicTests : MonoBehaviour
{
	public Text text;

	public void Start()
	{
		Dispatcher.Initialize();
	}

	public void Execute()
	{
		CleanLog();
		Thread thread = new Thread(ThExecute);
		thread.Start();
	}

	private void ThExecute()
	{
		Dispatcher.instance.ToMainThread(() =>
		{
			WriteLog("[0s]\tT1 executing on main thread");
		});
		Dispatcher.instance.ToMainThreadAfterDelay(5.0, () =>
		{
			WriteLog("[5s]\tT2 executing on main thread after 5 seconds delay");
		});
		Task task = Dispatcher.instance.TaskToMainThread(() =>
		{
			WriteLog("[0s]\tT3 executing on main thread controlled by task");
		});
		task.ContinueInMainThreadWith((Task t3c) =>
		{
			WriteLog("*[0s]\tT3 continued");
		});
		Task task2 = Task.RunInMainThread(() =>
		{
			WriteLog("[0s]\tT4 starts, 6 seconds delay");
			Thread.Sleep(6000);
			WriteLog("[6s]\tT4 finished 6 seconds delay");
		});
		task2.ContinueInMainThreadWith((Task t4c) =>
		{
			WriteLog("*[6s]\tT4 continued");
		});
		Task.Run(() =>
		{
			if (((DateTime?)null).Value.Second != 0)
			{
			}
		}).ContinueInMainThreadWith((Task t5c) =>
		{
			if (t5c.IsFaulted)
			{
				WriteLog("[0s]\tT5 is faulted as expected: {0}", t5c.Exception.InnerExceptions[0].Message);
			}
			else
			{
				WriteLog("ERROR!!!: T5 is not faulted!");
			}
		});
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		tcs.Task.ContinueInMainThreadWith((Task<bool> t) =>
		{
			WriteLog("*[8s]\tT6 is continued after completion source result is set");
		});
		Dispatcher.instance.ToMainThreadAfterDelay(8.0, () =>
		{
			WriteLog("[8s]\tT6 executing on main thread after 8 seconds delay, setting result");
			tcs.SetResult(true);
		});
		Task.WhenAll(Task.RunInMainThread(() =>
		{
			WriteLog("[0s]\tT7.1 is finished");
		}), Task.RunInMainThread(() =>
		{
			Thread.Sleep(5000);
			WriteLog("[5s]\tT7.2 is finished");
		}), Task.RunInMainThread(() =>
		{
			WriteLog("[0s]\tT7.3 is finished");
		}), Task.RunInMainThread(() =>
		{
			Thread.Sleep(2000);
			WriteLog("[2s]\tT7.4 is finished");
		}), Task.RunInMainThread(() =>
		{
			WriteLog("[0s]\tT7.5 is finished");
		})).ContinueInMainThreadWith((Task t7c) =>
		{
			WriteLog("*[5s]\tT7 is continued after all 7.* are finished");
		});
		Task.WhenAll(Task.Run(() =>
		{
		}), Task.Run(() =>
		{
			if (((DateTime?)null).Value.Second != 0)
			{
			}
		}), Task.Run(() =>
		{
		}), Task.Run(() =>
		{
			if (((DateTime?)null).Value.Second != 0)
			{
			}
		}), Task.Run(() =>
		{
		})).ContinueInMainThreadWith((Task t8c) =>
		{
			if (t8c.IsFaulted)
			{
				Exception ex = t8c.Exception.InnerExceptions[0];
				while (ex is U3D.AggregateException)
				{
					ex = ((U3D.AggregateException)ex).InnerExceptions[0];
				}
				Exception ex2 = t8c.Exception.InnerExceptions[1];
				while (ex2 is U3D.AggregateException)
				{
					ex2 = ((U3D.AggregateException)ex2).InnerExceptions[0];
				}
				WriteLog("[0s]\tT8 is faulted as expected: {0}, {1}", ex.Message, ex2.Message);
			}
			else
			{
				WriteLog("ERROR!!!: T8 is not faulted!");
			}
		});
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
}
