using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class AdImpressionEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long sessionId;

		private readonly string network;

		private readonly double revenue;

		private readonly string source;

		private readonly string placement;

		private readonly string unit;

		private readonly string inProgress;

		public AdImpressionEventEntity(long sessionId, string network, double revenue, string placement, string unit, string inProgress)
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
