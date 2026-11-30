using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory
{
	public class SetInventoryItemCheatMessage : Message
	{
		private readonly IPrimitiveData<SlotSourceDescription> _slotSource;

		private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

		private readonly IPrimitiveData<EquipSlotDescription> _equipSlot;

		private readonly IPrimitiveData<PocketSlotDescription> _pocketSlot;

		private readonly IPrimitiveData<InventoryItemDescription> _item;

		private readonly IPrimitiveData<int> _count;

		private readonly IPrimitiveData<int> _ammo;

		private readonly IPrimitiveData<int> _durability;

		private readonly IPrimitiveData<int> _cumulativePoints;

		private readonly IPrimitiveData<int> _entityId;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SlotSourceDescription SlotSource
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription InventorySlot
		{
			get
			{
				return null;
			}
		}

		public EquipSlotDescription EquipSlot
		{
			get
			{
				return null;
			}
		}

		public PocketSlotDescription PocketSlot
		{
			get
			{
				return null;
			}
		}

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int Ammo
		{
			get
			{
				return 0;
			}
		}

		public int Durability
		{
			get
			{
				return 0;
			}
		}

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public SetInventoryItemCheatMessage(SlotSourceDescription slotSource, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, PocketSlotDescription pocketSlot, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, int entityId)
		{
		}

		public SetInventoryItemCheatMessage()
		{
		}
	}
}
