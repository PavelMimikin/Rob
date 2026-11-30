using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class SocialPostEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long sessionId;

		private readonly long level;

		private readonly string socialNetwork;

		private readonly string postReason;

		private readonly string inProgress;

		public SocialPostEventEntity(long sessionId, long level, string socialNetwork, string postReason, string inProgress)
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
