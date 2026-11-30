using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetEnabledPhysicsDebugMessage : Message
	{
		private readonly IPrimitiveData<bool> _enable;

		public bool Enable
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

		public CheatSetEnabledPhysicsDebugMessage(bool enable)
		{
		}

		public CheatSetEnabledPhysicsDebugMessage()
		{
		}
	}
}
