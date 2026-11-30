using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public abstract class GarageSwapPlotVehicleWithInventoryMessage<T> : Message where T : class, IEnumItem
	{
		private readonly IPrimitiveData<T> _vehicleSlot;

		private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot;

		private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot;

		private readonly BattleEntityIdData _entityId;

		public T VehicleSlot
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

		protected GarageSwapPlotVehicleWithInventoryMessage(ReadOnlyEnum<T> @enum, int entityId, T vehicleSlot, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot)
		{
		}

		protected GarageSwapPlotVehicleWithInventoryMessage(ReadOnlyEnum<T> @enum)
		{
		}
	}
}
