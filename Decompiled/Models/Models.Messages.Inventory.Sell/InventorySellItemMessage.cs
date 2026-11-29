using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Sell;

public class InventorySellItemMessage : SellItemMessage
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<InventorySlotDescription> _slot;

	public InventorySlotDescription Slot => null;

	public override string Type => null;

	public override int TraderEntityId => 0;

	public InventorySellItemMessage(int entityId, InventorySlotDescription slot)
	{
	}

	public InventorySellItemMessage()
	{
	}
}
