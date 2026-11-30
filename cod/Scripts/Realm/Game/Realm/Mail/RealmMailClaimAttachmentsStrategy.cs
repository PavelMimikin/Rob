using System.Collections.Generic;
using Game.Global.Mail.Models;
using Models.Messages.Mail;
using Models.Models.Mail;

namespace Game.Realm.Mail
{
	public class RealmMailClaimAttachmentsStrategy : IMailClaimAttachmentsStrategy
	{
		public bool CanClaimAttachmentsHere()
		{
			return false;
		}

		public bool CanClaimAttachmentsNow()
		{
			return false;
		}

		public bool InventoryChanged()
		{
			return false;
		}

		public bool BuildCommands(MailModel mail, out IReadOnlyList<MailClaimItemAttachmentCommand> commands)
		{
			commands = null;
			return false;
		}
	}
}
