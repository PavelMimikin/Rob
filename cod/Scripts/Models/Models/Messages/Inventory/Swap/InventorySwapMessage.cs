using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class InventorySwapMessage : Message
	{
		private readonly IPrimitiveData<SlotSourceDescription> _fromSource;

		private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySourceSlot;

		private readonly IPrimitiveData<InventorySlotDescription> _fromInventoryDestinationSlot;

		private readonly IPrimitiveData<EquipSlotDescription> _fromEquipSlot;

		private readonly IPrimitiveData<PocketSlotDescription> _fromPocketSlot;

		private readonly BattleEntityIdData _fromEntityId;

		private readonly IPrimitiveData<SlotSourceDescription> _toSource;

		private readonly IPrimitiveData<InventorySlotDescription> _toInventorySourceSlot;

		private readonly IPrimitiveData<InventorySlotDescription> _toInventoryDestinationSlot;

		private readonly IPrimitiveData<EquipSlotDescription> _toEquipSlot;

		private readonly IPrimitiveData<PocketSlotDescription> _toPocketSlot;

		private readonly BattleEntityIdData _toEntityId;

		public SlotSourceDescription FromSource
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription FromInventorySourceSlot
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription FromInventoryDestinationSlot
		{
			get
			{
				return null;
			}
		}

		public EquipSlotDescription FromEquipSlot
		{
			get
			{
				return null;
			}
		}

		public PocketSlotDescription FromPocketSlot
		{
			get
			{
				return null;
			}
		}

		public int FromEntityId
		{
			get
			{
				return 0;
			}
		}

		public SlotSourceDescription ToSource
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription ToInventorySourceSlot
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription ToInventoryDestinationSlot
		{
			get
			{
				return null;
			}
		}

		public EquipSlotDescription ToEquipSlot
		{
			get
			{
				return null;
			}
		}

		public PocketSlotDescription ToPocketSlot
		{
			get
			{
				return null;
			}
		}

		public int ToEntityId
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public InventorySwapMessage(SlotSourceDescription fromSource, InventorySlotDescription fromInventorySourceSlot, InventorySlotDescription fromInventoryDestinationSlot, EquipSlotDescription fromEquipSlot, PocketSlotDescription fromPocketSlot, int fromEntityId, SlotSourceDescription toSource, InventorySlotDescription toInventorySourceSlot, InventorySlotDescription toInventoryDestinationSlot, EquipSlotDescription toEquipSlot, PocketSlotDescription toPocketSlot, int toEntityId)
		{
		}

		public InventorySwapMessage()
		{
		}
	}
}
