using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data.Mail;
using Models.Models.Mail;
using Models.References.Mail;

namespace Models.Messages.Mail;

public class CheatAddMailMessage : Message
{
	private readonly IPrimitiveData<MailDescription> _description;

	private readonly MailAttachmentsData _attachmentsData;

	public MailDescription Description => null;

	public MailAttachments Attachments => null;

	public override string Type => null;

	public CheatAddMailMessage(MailDescription description, MailAttachments attachments)
	{
	}

	public CheatAddMailMessage()
	{
	}
}
