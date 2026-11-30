using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Messages.Vehicle.Car
{
	public class SwapInventoryWithCarUpgradesMessage : Message
	{
		private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot;

		private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot;

		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<int> _upgradeType;

		private readonly IPrimitiveData<int> _slotIndex;

		public InventorySlotDescription FromInventorySlot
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

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public CarUpgradeType UpgradeType
		{
			get
			{
				return CarUpgradeType.Alarm;
			}
		}

		public int SlotIndex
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

		public SwapInventoryWithCarUpgradesMessage(InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot, int entityId, CarUpgradeType upgradeType, int slotIndex)
		{
		}

		public SwapInventoryWithCarUpgradesMessage()
		{
		}
	}
}
