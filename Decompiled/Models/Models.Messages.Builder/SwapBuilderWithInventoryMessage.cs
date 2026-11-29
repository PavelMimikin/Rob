using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Builder;

public class SwapBuilderWithInventoryMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot;

	private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot;

	public int EntityId => 0;

	public InventorySlotDescription FromInventorySlot => null;

	public InventorySlotDescription ToInventorySlot => null;

	public override string Type => null;

	public SwapBuilderWithInventoryMessage(int entityId, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot)
	{
	}

	public SwapBuilderWithInventoryMessage()
	{
	}
}
