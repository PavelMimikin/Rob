using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory;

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

	public override string Type => null;

	public SlotSourceDescription SlotSource => null;

	public InventorySlotDescription InventorySlot => null;

	public EquipSlotDescription EquipSlot => null;

	public PocketSlotDescription PocketSlot => null;

	public InventoryItemDescription Item => null;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public int EntityId => 0;

	public SetInventoryItemCheatMessage(SlotSourceDescription slotSource, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, PocketSlotDescription pocketSlot, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, int entityId)
	{
	}

	public SetInventoryItemCheatMessage()
	{
	}
}
