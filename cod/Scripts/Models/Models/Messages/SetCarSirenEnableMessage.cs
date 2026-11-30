using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class SetCarSirenEnableMessage : Message
	{
		private readonly IPrimitiveData<bool> _isEnabled;

		public bool IsEnabled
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

		public SetCarSirenEnableMessage(bool isEnabled)
		{
		}

		public SetCarSirenEnableMessage()
		{
		}
	}
}
