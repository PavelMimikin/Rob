using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages;

public class CargoExchangerRewardMessage : Message
{
	private readonly BattleEntityIdData _entityId;

	public int EntityId => 0;

	public override string Type => null;

	public CargoExchangerRewardMessage(int entityId)
	{
	}

	public CargoExchangerRewardMessage()
	{
	}
}
