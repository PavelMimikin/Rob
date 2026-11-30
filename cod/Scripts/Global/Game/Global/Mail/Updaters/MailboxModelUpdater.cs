using Core.Updater;
using Models.Models.Mail;

namespace Game.Global.Mail.Updaters
{
	public class MailboxModelUpdater : IUpdater
	{
		private readonly MailboxModel _mailboxModel;

		private long _lastChangeTs;

		public MailboxModelUpdater(MailboxModel mailboxModel)
		{
		}

		public void Update()
		{
		}

		private void Refresh()
		{
		}
	}
}
