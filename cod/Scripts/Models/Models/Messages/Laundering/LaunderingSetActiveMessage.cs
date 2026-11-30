using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Laundering
{
	public class LaunderingSetActiveMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<bool> _active;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public bool Active
		{
			get
			{
				return false;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public LaunderingSetActiveMessage(int entityId, bool active)
		{
		}

		public LaunderingSetActiveMessage()
		{
		}
	}
}
