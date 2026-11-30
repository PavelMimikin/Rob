using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public abstract class SpawnVehicleMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		protected SpawnVehicleMessage(int entityId)
		{
		}

		protected SpawnVehicleMessage()
		{
		}
	}
}
