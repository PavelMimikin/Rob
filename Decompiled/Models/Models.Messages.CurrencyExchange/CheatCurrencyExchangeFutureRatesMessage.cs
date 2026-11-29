using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.CurrencyExchange;

public class CheatCurrencyExchangeFutureRatesMessage : Message
{
	private readonly IPrimitiveData<int> _periodIndex;

	public int PeriodIndex => 0;

	public override string Type => null;

	public CheatCurrencyExchangeFutureRatesMessage(int periodIndex)
	{
	}

	public CheatCurrencyExchangeFutureRatesMessage()
	{
	}
}
