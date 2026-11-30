using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class ProgressionEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long sessionId;

		private readonly long level;

		private readonly string name;

		private readonly string source;

		private readonly int? difficulty;

		private readonly bool success;

		private readonly long duration;

		private readonly IReadOnlyDictionary<string, long> spent;

		private readonly IReadOnlyDictionary<string, long> earned;

		public ProgressionEventEntity(long sessionId, long level, string name, string source, int? difficulty, bool success, long duration, IReadOnlyDictionary<string, long> spent, IReadOnlyDictionary<string, long> earned)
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
