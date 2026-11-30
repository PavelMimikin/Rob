using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data.Mail;
using Models.Models.Mail;
using Models.References.Mail;

namespace Models.Messages.Mail
{
	public class CheatAddMailMessage : Message
	{
		private readonly IPrimitiveData<MailDescription> _description;

		private readonly MailAttachmentsData _attachmentsData;

		public MailDescription Description
		{
			get
			{
				return null;
			}
		}

		public MailAttachments Attachments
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

		public CheatAddMailMessage(MailDescription description, MailAttachments attachments)
		{
		}

		public CheatAddMailMessage()
		{
		}
	}
}
