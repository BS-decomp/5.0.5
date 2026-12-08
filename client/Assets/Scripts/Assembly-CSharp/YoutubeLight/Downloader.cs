using System;

namespace YoutubeLight
{
	public abstract class Downloader
	{
		public int? BytesToDownload { get; private set; }

		public string SavePath { get; private set; }

		public VideoInfo Video { get; private set; }

		public event EventHandler DownloadFinished;

		public event EventHandler DownloadStarted;

		protected Downloader(VideoInfo video, string savePath, int? bytesToDownload = null)
		{
			if (video == null)
			{
				throw new ArgumentNullException("video");
			}
			if (savePath == null)
			{
				throw new ArgumentNullException("savePath");
			}
			Video = video;
			SavePath = savePath;
			BytesToDownload = bytesToDownload;
		}

		public abstract void Execute();

		protected void OnDownloadFinished(EventArgs e)
		{
			if (DownloadFinished != null)
			{
				DownloadFinished(this, e);
			}
		}

		protected void OnDownloadStarted(EventArgs e)
		{
			if (DownloadStarted != null)
			{
				DownloadStarted(this, e);
			}
		}
	}
}
