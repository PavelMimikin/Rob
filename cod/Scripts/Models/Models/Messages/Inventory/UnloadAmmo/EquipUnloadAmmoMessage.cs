using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.UnloadAmmo
{
	public class EquipUnloadAmmoMessage : UnloadAmmoMessage
	{
		private readonly IPrimitiveData<EquipSlotDescription> _slot;

		public EquipSlotDescription Slot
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

		public EquipUnloadAmmoMessage(EquipSlotDescription slot)
		{
		}

		public EquipUnloadAmmoMessage()
		{
		}
	}
}
