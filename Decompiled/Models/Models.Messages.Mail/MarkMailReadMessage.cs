using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Mail;

public class MarkMailReadMessage : Message
{
	private readonly IPrimitiveData<int> _mailId;

	public int MailId => 0;

	public override string Type => null;

	public MarkMailReadMessage(int mailId)
	{
	}

	public MarkMailReadMessage()
	{
	}
}
