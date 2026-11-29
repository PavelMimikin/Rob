using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Sell;

public class PocketSellItemMessage : SellItemMessage
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<PocketSlotDescription> _slot;

	public override int TraderEntityId => 0;

	public PocketSlotDescription Slot => null;

	public override string Type => null;

	public PocketSellItemMessage(int entityId, PocketSlotDescription slot)
	{
	}

	public PocketSellItemMessage()
	{
	}
}
