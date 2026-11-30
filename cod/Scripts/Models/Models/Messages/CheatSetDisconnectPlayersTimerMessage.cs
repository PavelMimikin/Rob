using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetDisconnectPlayersTimerMessage : Message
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

		public CheatSetDisconnectPlayersTimerMessage(long time)
		{
		}

		public CheatSetDisconnectPlayersTimerMessage()
		{
		}
	}
}
