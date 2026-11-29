using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Roulette;

namespace Models.Messages.Roulette;

public class RevokeRouletteBetMessage : Message
{
	private readonly BattleEntityIdData _entityId;

	private readonly IPrimitiveData<RouletteBetDescription> _betDescription;

	public int EntityId => 0;

	public RouletteBetDescription BetDescription => null;

	public override string Type => null;

	public RevokeRouletteBetMessage(int entityId, RouletteBetDescription betDescription)
	{
	}

	public RevokeRouletteBetMessage()
	{
	}
}
