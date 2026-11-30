namespace DevToDev.Analytics.UnityWrapper.Windows
{
	internal sealed class DTDAnalyticsConfiguration
	{
		public DTDLogLevel LogLevel { get; set; }

		public int? CurrentLevel { get; set; }

		public string UserId { get; set; }

		public string ApplicationVersion { get; set; }

		public DTDTrackingStatus TrackingAvailability { get; set; }

		internal DTDAnalyticsConfiguration Clone()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
