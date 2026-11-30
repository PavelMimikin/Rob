using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data;

namespace Models.Messages.Settlement
{
	public abstract class GarageSwapVehiclesMessage<T> : Message where T : class, IEnumItem
	{
		private readonly IPrimitiveData<T> _first;

		private readonly IPrimitiveData<T> _second;

		private readonly BattleEntityIdData _entityId;

		public T First
		{
			get
			{
				return null;
			}
		}

		public T Second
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

		protected GarageSwapVehiclesMessage(ReadOnlyEnum<T> @enum, int entityId, T first, T second)
		{
		}

		protected GarageSwapVehiclesMessage(ReadOnlyEnum<T> @enum)
		{
		}
	}
}
