using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CopRequestSirenBuffMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		public override string Type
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

		public CopRequestSirenBuffMessage(int entityId)
		{
		}

		public CopRequestSirenBuffMessage()
		{
		}
	}
}
