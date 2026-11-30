using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public abstract class GarageVehicleInventoryMessage<T> : Message where T : class, IEnumItem
	{
		private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

		private readonly BattleEntityIdData _entityId;

		private readonly IPrimitiveData<T> _vehicleSlot;

		public InventorySlotDescription InventorySlotDescription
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

		public T VehicleSlot
		{
			get
			{
				return null;
			}
		}

		protected GarageVehicleInventoryMessage(ReadOnlyEnum<T> @enum, int entityId, InventorySlotDescription inventorySlotDescription, T vehicleSlot)
		{
		}

		protected GarageVehicleInventoryMessage(ReadOnlyEnum<T> @enum)
		{
		}
	}
}
