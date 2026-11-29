using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap;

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

	public SlotSourceDescription FromSource => null;

	public InventorySlotDescription FromInventorySourceSlot => null;

	public InventorySlotDescription FromInventoryDestinationSlot => null;

	public EquipSlotDescription FromEquipSlot => null;

	public PocketSlotDescription FromPocketSlot => null;

	public int FromEntityId => 0;

	public SlotSourceDescription ToSource => null;

	public InventorySlotDescription ToInventorySourceSlot => null;

	public InventorySlotDescription ToInventoryDestinationSlot => null;

	public EquipSlotDescription ToEquipSlot => null;

	public PocketSlotDescription ToPocketSlot => null;

	public int ToEntityId => 0;

	public override string Type => null;

	public InventorySwapMessage(SlotSourceDescription fromSource, InventorySlotDescription fromInventorySourceSlot, InventorySlotDescription fromInventoryDestinationSlot, EquipSlotDescription fromEquipSlot, PocketSlotDescription fromPocketSlot, int fromEntityId, SlotSourceDescription toSource, InventorySlotDescription toInventorySourceSlot, InventorySlotDescription toInventoryDestinationSlot, EquipSlotDescription toEquipSlot, PocketSlotDescription toPocketSlot, int toEntityId)
	{
	}

	public InventorySwapMessage()
	{
	}
}
