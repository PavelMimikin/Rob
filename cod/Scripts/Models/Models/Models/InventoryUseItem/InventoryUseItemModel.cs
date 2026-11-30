using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.InventoryUseItem
{
	public class InventoryUseItemModel
	{
		private readonly IPrimitiveData<long> _endTs;

		private readonly IPrimitiveData<ItemActionTypeDescription> _itemActionType;

		private readonly IPrimitiveData<InventorySlotDescription> _sourceInventorySlot;

		private readonly IPrimitiveData<PocketSlotDescription> _sourcePocketSlot;

		private readonly IPrimitiveData<InventorySlotDescription> _targetInventorySlot;

		private readonly IPrimitiveData<EquipSlotDescription> _targetEquipSlot;

		public bool IsStarted
		{
			get
			{
				return false;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public ItemActionTypeDescription ItemActionType
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription SourceInventorySlot
		{
			get
			{
				return null;
			}
		}

		public PocketSlotDescription SourcePocketSlot
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription TargetInventorySlot
		{
			get
			{
				return null;
			}
		}

		public EquipSlotDescription TargetEquipSlot
		{
			get
			{
				return null;
			}
		}

		public InventoryUseItemModel(IPrimitiveData<long> endTs, IPrimitiveData<ItemActionTypeDescription> itemActionType, IPrimitiveData<InventorySlotDescription> sourceInventorySlot, IPrimitiveData<PocketSlotDescription> sourcePocketSlot, IPrimitiveData<InventorySlotDescription> targetInventorySlot, IPrimitiveData<EquipSlotDescription> targetEquipSlot)
		{
		}

		public void Start(ItemActionTypeDescription itemActionType, InventorySlotDescription sourceInventorySlot, PocketSlotDescription sourcePocketSlot, InventorySlotDescription targetInventorySlot, EquipSlotDescription targetEquipSlot, long endUseTs)
		{
		}

		public void Stop()
		{
		}
	}
}
