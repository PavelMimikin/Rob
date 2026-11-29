using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.InventoryUseItem;

public class InventoryUseItemModel
{
	private readonly IPrimitiveData<long> _endTs;

	private readonly IPrimitiveData<ItemActionTypeDescription> _itemActionType;

	private readonly IPrimitiveData<InventorySlotDescription> _sourceInventorySlot;

	private readonly IPrimitiveData<PocketSlotDescription> _sourcePocketSlot;

	private readonly IPrimitiveData<InventorySlotDescription> _targetInventorySlot;

	private readonly IPrimitiveData<EquipSlotDescription> _targetEquipSlot;

	public bool IsStarted => false;

	public long EndTs => 0L;

	public ItemActionTypeDescription ItemActionType => null;

	public InventorySlotDescription SourceInventorySlot => null;

	public PocketSlotDescription SourcePocketSlot => null;

	public InventorySlotDescription TargetInventorySlot => null;

	public EquipSlotDescription TargetEquipSlot => null;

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
