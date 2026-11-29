using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Builder;

public class CheckSpawnLootOnSwapBuilderWithInventoryMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

	public int EntityId => 0;

	public InventorySlotDescription InventorySlot => null;

	public override string Type => null;

	public CheckSpawnLootOnSwapBuilderWithInventoryMessage(int entityId, InventorySlotDescription inventorySlot)
	{
	}

	public CheckSpawnLootOnSwapBuilderWithInventoryMessage()
	{
	}
}
