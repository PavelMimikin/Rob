using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal class RealCurrencyPaymentEventEntity : IEventEntity
	{
		private readonly string code;

		private readonly long timestamp;

		private readonly long sessionId;

		private readonly long level;

		private readonly double price;

		private readonly string orderId;

		private readonly string productId;

		private readonly string currencyCode;

		private readonly string inProgress;

		public RealCurrencyPaymentEventEntity(long level, long sessionId, double price, string orderId, string productId, string currencyCode, string inProgress)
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
