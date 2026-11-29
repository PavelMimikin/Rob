using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Builder;

public class FromInventoryToBuilderMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<InventorySlotDescription> _slot;

	public int EntityId => 0;

	public InventorySlotDescription InventorySlotDescription => null;

	public override string Type => null;

	public FromInventoryToBuilderMessage(int entityId, InventorySlotDescription slot)
	{
	}

	public FromInventoryToBuilderMessage()
	{
	}
}
