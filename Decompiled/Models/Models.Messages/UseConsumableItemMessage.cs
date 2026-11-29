using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages;

public class UseConsumableItemMessage : Message
{
	private readonly IPrimitiveData<int> _inventoryEntityId;

	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

	public int InventoryEntityId => 0;

	public InventorySlotDescription InventorySlot => null;

	public override string Type => null;

	public UseConsumableItemMessage()
	{
	}

	public UseConsumableItemMessage(int inventoryEntityId, InventorySlotDescription inventorySlot)
	{
	}
}
