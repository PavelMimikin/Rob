using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Builder
{
	public class BuilderUnsetMessage : Message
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

		public BuilderUnsetMessage(int entityId)
		{
		}

		public BuilderUnsetMessage()
		{
		}
	}
}
