using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetPersonalDisconnectTimerMessage : Message
	{
		private readonly IPrimitiveData<long> _time;

		public long Time
		{
			get
			{
				return 0L;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatSetPersonalDisconnectTimerMessage(long time)
		{
		}

		public CheatSetPersonalDisconnectTimerMessage()
		{
		}
	}
}
