using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class CurrencyAccrualEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long level;

		private readonly long sessionId;

		private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> bought;

		private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> earned;

		public CurrencyAccrualEventEntity(long timestamp, long level, long sessionId, IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> bought, IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> earned)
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
