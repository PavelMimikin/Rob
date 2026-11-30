using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class InventoryMoveMessage : Message
	{
		private readonly IPrimitiveData<SlotSourceDescription> _fromSource;

		private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot;

		private readonly IPrimitiveData<EquipSlotDescription> _fromEquipSlot;

		private readonly IPrimitiveData<PocketSlotDescription> _fromPocketSlot;

		private readonly BattleEntityIdData _fromEntityId;

		private readonly IPrimitiveData<int> _count;

		private readonly IPrimitiveData<SlotSourceDescription> _toSource;

		private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot;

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

		public InventorySlotDescription FromInventorySlot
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

		public int Count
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

		public InventorySlotDescription ToInventorySlot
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

		public InventoryMoveMessage(SlotSourceDescription fromSource, InventorySlotDescription fromInventorySlot, EquipSlotDescription fromEquipSlot, PocketSlotDescription fromPocketSlot, int fromEntityId, int count, SlotSourceDescription toSource, InventorySlotDescription toInventorySlot, EquipSlotDescription toEquipSlot, PocketSlotDescription toPocketSlot, int toEntityId)
		{
		}

		public InventoryMoveMessage()
		{
		}
	}
}
