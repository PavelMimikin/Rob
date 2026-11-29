using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.UnloadAmmo;

public class InventoryUnloadAmmoMessage : UnloadAmmoMessage
{
	private readonly IPrimitiveData<InventorySlotDescription> _slot;

	public InventorySlotDescription Slot => null;

	public override string Type => null;

	public InventoryUnloadAmmoMessage(InventorySlotDescription slot)
	{
	}

	public InventoryUnloadAmmoMessage()
	{
	}
}
