using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class TrackingStatusEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly bool trackingAllowed;

		private readonly string inProgress;

		public TrackingStatusEventEntity(bool trackingAllowed, string inProgress)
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
