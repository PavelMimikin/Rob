using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class ReferralEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long sessionId;

		private readonly string source;

		private readonly string campaign;

		private readonly string content;

		private readonly string medium;

		private readonly string term;

		private readonly string inProgress;

		public ReferralEventEntity(long sessionId, string source, string campaign, string content, string medium, string term, string inProgress)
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
