using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Mail
{
	public class MarkMailReadMessage : Message
	{
		private readonly IPrimitiveData<int> _mailId;

		public int MailId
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

		public MarkMailReadMessage(int mailId)
		{
		}

		public MarkMailReadMessage()
		{
		}
	}
}
