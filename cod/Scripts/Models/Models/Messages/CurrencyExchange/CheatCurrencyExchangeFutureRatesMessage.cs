using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.CurrencyExchange
{
	public class CheatCurrencyExchangeFutureRatesMessage : Message
	{
		private readonly IPrimitiveData<int> _periodIndex;

		public int PeriodIndex
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatCurrencyExchangeFutureRatesMessage(int periodIndex)
		{
		}

		public CheatCurrencyExchangeFutureRatesMessage()
		{
		}
	}
}
