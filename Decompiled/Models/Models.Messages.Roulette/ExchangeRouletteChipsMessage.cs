using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Roulette;

namespace Models.Messages.Roulette;

public class ExchangeRouletteChipsMessage : Message
{
	private readonly BattleEntityIdData _entityId;

	private readonly IPrimitiveData<RouletteChipDescription> _chipDescription;

	private readonly IPrimitiveData<int> _amount;

	private readonly IPrimitiveData<bool> _isSellingChips;

	public int EntityId => 0;

	public RouletteChipDescription ChipDescription => null;

	public int Amount => 0;

	public bool IsSellingChips => false;

	public override string Type => null;

	public ExchangeRouletteChipsMessage(int entityId, RouletteChipDescription chipDescription, int amount, bool isSellingChips)
	{
	}

	public ExchangeRouletteChipsMessage()
	{
	}
}
