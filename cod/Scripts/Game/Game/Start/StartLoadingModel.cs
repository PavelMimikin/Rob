using Analytics.GameStart;

namespace Game.Start
{
	public class StartLoadingModel
	{
		private bool _isEnd;

		public GameStartStep Step { get; set; }

		public bool ShowDownloading { get; set; }

		public float Progress { get; set; }

		public string DownloadingText { get; set; }

		public long TotalLoadingBytes { get; set; }

		public bool IsVisible
		{
			get
			{
				return false;
			}
		}

		public void End()
		{
		}
	}
}
