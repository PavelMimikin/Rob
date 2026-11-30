namespace DevToDev.Analytics
{
	public class DTDAnalyticsConfiguration
	{
		public DTDLogLevel LogLevel { get; set; }

		public int? CurrentLevel { get; set; }

		public string UserId { get; set; }

		public string ApplicationVersion { get; set; }

		public DTDTrackingStatus TrackingAvailability { get; set; }

		public override string ToString()
		{
			return null;
		}

		internal DTDAnalyticsConfiguration Clone()
		{
			return null;
		}
	}
}
