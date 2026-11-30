using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class TutorialEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long level;

		private readonly long sessionId;

		private readonly long step;

		private readonly string inProgress;

		public TutorialEventEntity(long level, long sessionId, long step, string inProgress)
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
