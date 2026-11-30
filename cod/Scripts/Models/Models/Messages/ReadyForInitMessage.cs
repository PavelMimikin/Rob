using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class ReadyForInitMessage : Message
	{
		private readonly IPrimitiveData<bool> _isReconnectToActiveSession;

		public bool IsReconnectToActiveSession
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

		public ReadyForInitMessage(bool isReconnectToActiveSession)
		{
		}

		public ReadyForInitMessage()
		{
		}
	}
}
