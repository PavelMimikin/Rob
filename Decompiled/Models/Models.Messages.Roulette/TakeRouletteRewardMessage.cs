using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Inventory;
using Models.References.Roulette;

namespace Models.Messages.Roulette;

public class TakeRouletteRewardMessage : Message
{
	private readonly BattleEntityIdData _entityId;

	private readonly IPrimitiveData<RouletteChipDescription> _chipDescription;

	private readonly IPrimitiveData<int> _amount;

	private readonly IPrimitiveData<InventorySlotDescription> _slot;

	public int EntityId => 0;

	public RouletteChipDescription ChipDescription => null;

	public int Amount => 0;

	public InventorySlotDescription Slot => null;

	public override string Type => null;

	public TakeRouletteRewardMessage(int entityId, RouletteChipDescription chipDescription, int amount, InventorySlotDescription slot)
	{
	}

	public TakeRouletteRewardMessage()
	{
	}
}
