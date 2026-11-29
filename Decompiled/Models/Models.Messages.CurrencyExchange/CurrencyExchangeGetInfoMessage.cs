using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages.CurrencyExchange;

public class CurrencyExchangeGetInfoMessage : Message
{
	private readonly BattleEntityIdData _entityId;

	public int EntityId => 0;

	public override string Type => null;

	public CurrencyExchangeGetInfoMessage(int entityId)
	{
	}

	public CurrencyExchangeGetInfoMessage()
	{
	}
}
