using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal sealed class PushOpenedEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long sessionId;

		private readonly long pushId;

		private readonly string buttonId;

		private readonly string inProgress;

		public PushOpenedEventEntity(long sessionId, long pushId, string buttonId, string inProgress)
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
