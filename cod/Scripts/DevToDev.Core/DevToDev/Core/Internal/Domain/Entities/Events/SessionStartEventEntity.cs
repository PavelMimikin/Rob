using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class SessionStartEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long sessionId;

		private readonly long level;

		private readonly string inProgress;

		public SessionStartEventEntity(long sessionId, long level, string inProgress)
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
