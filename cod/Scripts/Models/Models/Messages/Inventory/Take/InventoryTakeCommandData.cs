using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Take
{
	public class InventoryTakeCommandData : CompositeData
	{
		private readonly IPrimitiveData<int> _entityIdIndex;

		private readonly IPrimitiveData<InventoryTakeCommandTypeDescription> _type;

		private readonly IPrimitiveData<InventorySlotDescription> _fromSlot;

		private readonly IPrimitiveData<int> _toSlotIndex;

		private readonly IPrimitiveData<int> _count;

		public void Set(InventoryTakeCommand command)
		{
		}

		public InventoryTakeCommand Get()
		{
			return null;
		}
	}
}
