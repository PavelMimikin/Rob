using System.Collections.Generic;
using Framework.Ecs.Message;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Mail
{
	public class ClaimMailAttachmentsMessage : Message
	{
		private readonly IPrimitiveData<int> _mailId;

		private readonly ListData<MailClaimItemAttachmentCommandData> _commands;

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

		public ClaimMailAttachmentsMessage(int mailId)
		{
		}

		public ClaimMailAttachmentsMessage(int mailId, IReadOnlyList<MailClaimItemAttachmentCommand> commands)
		{
		}

		public ClaimMailAttachmentsMessage()
		{
		}

		public List<MailClaimItemAttachmentCommand> GetCommands()
		{
			return null;
		}
	}
}
