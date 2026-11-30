using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.GrandHeist;

namespace Models.Messages
{
	public class CheatSendGrandHeistNotificationMessage : Message
	{
		private readonly IPrimitiveData<GrandHeistDescription> _grandHeist;

		public GrandHeistDescription GrandHeist
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatSendGrandHeistNotificationMessage(GrandHeistDescription grandHeist)
		{
		}

		public CheatSendGrandHeistNotificationMessage()
		{
		}
	}
}
