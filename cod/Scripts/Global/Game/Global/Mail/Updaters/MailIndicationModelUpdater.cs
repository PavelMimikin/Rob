using System;
using Core.Updater;
using Game.Global.Mail.Models;
using Game.Global.SkinCenter;
using Models.Models.Mail;

namespace Game.Global.Mail.Updaters
{
	public class MailIndicationModelUpdater : IUpdater
	{
		private const int _mailRecheckIntervalFrames = 30;

		private readonly MailboxModel _mailboxModel;

		private readonly Func<SkinCenterModel> _skinCenterModelProvider;

		private readonly MailIndicationModel _indicationModel;

		private MailAttachmentOwnedSkins _ownedSkins;

		private long _wasMailboxChangeTs;

		private int _framesUntilMailRecheck;

		public MailIndicationModelUpdater(MailboxModel mailboxModel, Func<SkinCenterModel> skinCenterModelProvider, MailIndicationModel indicationModel)
		{
		}

		public void Update()
		{
		}

		private bool TryGetOwnedSkins(out MailAttachmentOwnedSkins ownedSkins)
		{
			ownedSkins = null;
			return false;
		}
	}
}
