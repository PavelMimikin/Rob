using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory;

public class BuyInventoryItemMessage : Message
{
	private readonly IPrimitiveData<int> _traderEntityId;

	private readonly IPrimitiveData<int> _itemIndex;

	private readonly IPrimitiveData<SlotSourceDescription> _slotSource;

	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

	private readonly IPrimitiveData<EquipSlotDescription> _equipSlot;

	private readonly IPrimitiveData<PocketSlotDescription> _pocketSlot;

	private readonly IPrimitiveData<int> _count;

	public int TraderEntityId => 0;

	public int ItemIndex => 0;

	public SlotSourceDescription SlotSource => null;

	public InventorySlotDescription InventorySlot => null;

	public EquipSlotDescription EquipSlot => null;

	public PocketSlotDescription PocketSlot => null;

	public int Count => 0;

	public override string Type => null;

	public BuyInventoryItemMessage(int traderEntityId, int itemIndex, SlotSourceDescription slotSource, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, PocketSlotDescription pocketSlot, int count)
	{
	}

	public BuyInventoryItemMessage()
	{
	}
}
