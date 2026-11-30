using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetVipMessage : Message
	{
		private readonly IPrimitiveData<long> _milliseconds;

		public long Milliseconds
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

		public CheatSetVipMessage(long milliseconds)
		{
		}

		public CheatSetVipMessage()
		{
		}
	}
}
