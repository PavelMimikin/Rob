using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Roulette;

namespace Models.Messages.Roulette;

public class ApplyRouletteBetMessage : Message
{
	private readonly BattleEntityIdData _entityId;

	private readonly IPrimitiveData<RouletteBetDescription> _betDescription;

	private readonly IPrimitiveData<RouletteChipDescription> _chipDescription;

	public int EntityId => 0;

	public RouletteBetDescription BetDescription => null;

	public RouletteChipDescription ChipDescription => null;

	public override string Type => null;

	public ApplyRouletteBetMessage(int entityId, RouletteBetDescription betDescription, RouletteChipDescription chipDescription)
	{
	}

	public ApplyRouletteBetMessage()
	{
	}
}
