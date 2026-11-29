using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory;

public class CheatFillExternalInventoryMessage : Message
{
	private readonly IPrimitiveData<int> _externalInventoryEntityId;

	private readonly IPrimitiveData<InventoryItemDescription> _item;

	public int ExternalInventoryEntityId => 0;

	public InventoryItemDescription Item => null;

	public override string Type => null;

	public CheatFillExternalInventoryMessage(int externalInventoryEntityId, InventoryItemDescription item)
	{
	}

	public CheatFillExternalInventoryMessage()
	{
	}
}
