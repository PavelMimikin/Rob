using Framework.Ecs.Message;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Messages.Inventory.Unset
{
	public abstract class InventoryUnsetMessage<T> : Message, IInventoryUnsetMessage, IMessage, IData where T : class, IEnumItem
	{
		private readonly IPrimitiveData<T> _slot;

		public T Slot
		{
			get
			{
				return null;
			}
		}

		protected InventoryUnsetMessage(ReadOnlyEnum<T> @enum, T slot)
		{
		}

		protected InventoryUnsetMessage(ReadOnlyEnum<T> @enum)
		{
		}
	}
}
