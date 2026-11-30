using Core.Updater;
using Game.Global.Mail.Views;
using Models.Models.Mail;

namespace Game.Global.Mail.Updaters
{
	public class MailboxCapacityCounterViewUpdater : IUpdater
	{
		private readonly MailboxModel _mailboxModel;

		private readonly MailDialogView _view;

		private readonly MailAttachmentOwnedSkins _ownedSkins;

		private int _wasMailboxCount;

		private bool _wasHasDeletableMail;

		private bool _wasInit;

		public MailboxCapacityCounterViewUpdater(MailboxModel mailboxModel, MailDialogView view, MailAttachmentOwnedSkins ownedSkins)
		{
		}

		public void Update()
		{
		}

		private void Refresh()
		{
		}

		private bool HasDeletableMail()
		{
			return false;
		}
	}
}
