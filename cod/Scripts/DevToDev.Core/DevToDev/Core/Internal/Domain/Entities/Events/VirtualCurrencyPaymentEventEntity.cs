using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class VirtualCurrencyPaymentEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long level;

		private readonly long sessionId;

		private readonly int purchaseAmount;

		private readonly string purchaseId;

		private readonly string purchaseType;

		private readonly IReadOnlyDictionary<string, int> purchasePrice;

		private readonly string inProgress;

		public VirtualCurrencyPaymentEventEntity(long level, long sessionId, int purchaseAmount, string purchaseId, string purchaseType, IReadOnlyDictionary<string, int> purchasePrice, string inProgress)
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
