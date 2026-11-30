using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class LevelUpEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long level;

		private readonly long sessionId;

		private readonly IReadOnlyDictionary<string, long> balance;

		private readonly IReadOnlyDictionary<string, long> spent;

		private readonly IReadOnlyDictionary<string, long> earned;

		private readonly IReadOnlyDictionary<string, long> bought;

		private readonly string inProgress;

		public LevelUpEventEntity(long level, long sessionId, IReadOnlyDictionary<string, long> balance, IReadOnlyDictionary<string, long> spent, IReadOnlyDictionary<string, long> earned, IReadOnlyDictionary<string, long> bought, string inProgress)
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
