using System.Collections.Generic;
using Framework.Ecs.Message;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Mail;

public class RemoveMailsMessage : Message
{
	private readonly ListData<IPrimitiveData<int>> _mailIds;

	public List<int> MailIds => null;

	public override string Type => null;

	public RemoveMailsMessage(List<int> mailIds)
	{
	}

	public RemoveMailsMessage()
	{
	}
}
