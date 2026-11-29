using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Messages.Vehicle.Car;

public class SwapInventoryWithCarUpgradesMessage : Message
{
	private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot;

	private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot;

	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<int> _upgradeType;

	private readonly IPrimitiveData<int> _slotIndex;

	public InventorySlotDescription FromInventorySlot => null;

	public InventorySlotDescription ToInventorySlot => null;

	public int EntityId => 0;

	public CarUpgradeType UpgradeType => CarUpgradeType.Alarm;

	public int SlotIndex => 0;

	public override string Type => null;

	public SwapInventoryWithCarUpgradesMessage(InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot, int entityId, CarUpgradeType upgradeType, int slotIndex)
	{
	}

	public SwapInventoryWithCarUpgradesMessage()
	{
	}
}
