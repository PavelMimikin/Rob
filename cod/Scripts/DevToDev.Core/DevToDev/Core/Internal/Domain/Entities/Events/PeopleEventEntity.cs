using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal sealed class PeopleEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long level;

		private readonly long sessionId;

		private readonly IReadOnlyDictionary<string, object> parameters;

		private readonly string inProgress;

		public PeopleEventEntity(long level, long sessionId, IReadOnlyDictionary<string, object> parameters, string inProgress)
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
