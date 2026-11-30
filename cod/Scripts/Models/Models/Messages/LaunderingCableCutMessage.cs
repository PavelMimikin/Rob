using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class LaunderingCableCutMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		public int EntityId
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

		public LaunderingCableCutMessage(int entityId)
		{
		}

		public LaunderingCableCutMessage()
		{
		}
	}
}
