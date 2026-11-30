using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public abstract class DefenseBlockSlotInventoryMessage : Message
	{
		private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _defenseBlockSlot;

		public InventorySlotDescription InventorySlot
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

		public DefenseBlockModuleSlotDescription DefenseBlockSlot
		{
			get
			{
				return null;
			}
		}

		protected DefenseBlockSlotInventoryMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> @enum, InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot)
		{
		}

		protected DefenseBlockSlotInventoryMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> @enum)
		{
		}
	}
}
