using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class DeviceInfoEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly string osVersion;

		private readonly string os;

		private readonly long displayPpi;

		private readonly string displayResolution;

		private readonly double displayDiagonal;

		private readonly string manufacturer;

		private readonly string model;

		private readonly int timeZoneOffset;

		private readonly bool? isLimitAdTrackingEnabled;

		private readonly string advertisingId;

		private readonly string uuid;

		private readonly string inProgress;

		private readonly int deviceType;

		public DeviceInfoEventEntity(string osVersion, string os, long displayPpi, string displayResolution, double displayDiagonal, string manufacturer, string model, int timeZoneOffset, bool? isLimitAdTrackingEnabled, string advertisingId, string uuid, string inProgress, int deviceType)
		{
		}

		public string GetCode()
		{
			return null;
		}

		public JObject GetJson()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
