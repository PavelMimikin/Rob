using System.Collections.Generic;
using Models.Messages.Mail;
using Models.Models.Mail;

namespace Game.Global.Mail.Models
{
	public interface IMailClaimAttachmentsStrategy
	{
		bool CanClaimAttachmentsHere();

		bool CanClaimAttachmentsNow();

		bool InventoryChanged();

		bool BuildCommands(MailModel mail, out IReadOnlyList<MailClaimItemAttachmentCommand> commands);
	}
}
