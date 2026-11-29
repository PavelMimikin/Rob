using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Messages.CurrencyExchange;

public class CurrencyExchangeMessage : Message
{
	private readonly IPrimitiveData<bool> _isBuying;

	private readonly BattleEntityIdData _entityId;

	private readonly IPrimitiveData<int> _cryptoAmount;

	private readonly IPrimitiveData<int> _periodIndex;

	public bool IsBuying => false;

	public int EntityId => 0;

	public int CryptoAmount => 0;

	public int PeriodIndex => 0;

	public override string Type => null;

	public CurrencyExchangeMessage(bool isBuying, int entityId, int amount, int periodIndex)
	{
	}

	public CurrencyExchangeMessage()
	{
	}
}
