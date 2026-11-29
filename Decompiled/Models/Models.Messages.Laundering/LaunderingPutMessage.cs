using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Laundering;

public class LaunderingPutMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<InventorySlotDescription> _slot;

	public int EntityId => 0;

	public InventorySlotDescription Slot => null;

	public override string Type => null;

	public LaunderingPutMessage(int entityId, InventorySlotDescription slot)
	{
	}

	public LaunderingPutMessage()
	{
	}
}
