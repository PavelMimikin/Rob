using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.UnloadAmmo
{
	public class InventoryUnloadAmmoMessage : UnloadAmmoMessage
	{
		private readonly IPrimitiveData<InventorySlotDescription> _slot;

		public InventorySlotDescription Slot
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public InventoryUnloadAmmoMessage(InventorySlotDescription slot)
		{
		}

		public InventoryUnloadAmmoMessage()
		{
		}
	}
}
