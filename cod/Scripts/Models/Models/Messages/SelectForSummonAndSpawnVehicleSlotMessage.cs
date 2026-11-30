using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Messages
{
	public abstract class SelectForSummonAndSpawnVehicleSlotMessage<T> : Message where T : EnumItem
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<T> _slot;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public T Slot
		{
			get
			{
				return null;
			}
		}

		protected SelectForSummonAndSpawnVehicleSlotMessage(ReadOnlyEnum<T> @enum, int entityId, T slot)
		{
		}

		protected SelectForSummonAndSpawnVehicleSlotMessage(ReadOnlyEnum<T> @enum)
		{
		}
	}
}
