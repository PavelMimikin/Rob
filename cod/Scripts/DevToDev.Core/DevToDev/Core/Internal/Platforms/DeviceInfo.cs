using DevToDev.Core.Internal.Domain.Entries.Analytics;

namespace DevToDev.Core.Internal.Platforms
{
	internal sealed class DeviceInfo
	{
		public string SystemLanguage { get; set; }

		public string Os { get; set; }

		public string OsVersion { get; set; }

		public string Manufacturer { get; set; }

		public string Model { get; set; }

		public int TimeZoneOffset { get; set; }

		public bool? IsLimitAdTrackingEnabled { get; set; }

		public string UserAgent { get; set; }

		public string AdvertisingId { get; set; }

		public string SerialId { get; set; }

		public string EasClientDeviceInformationId { get; set; }

		public string DeviceIdentifier { get; set; }

		public string Engine { get; set; }

		public DeviceType DeviceType { get; set; }
	}
}
