using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Mail.Models;
using Game.Global.Mail.Views;
using Game.Global.Models;
using Models.Models.Mail;

namespace Game.Global.Mail.Updaters
{
	public class MailDialogListMailViewUpdater : UpdaterPoolItem, IUpdater
	{
		private MailModel _mail;

		private MailDialogModel _dialogModel;

		private MailDialogListItemView _view;

		private MailViewDescriptions _mailViewDescriptions;

		private RegionUserModel _regionUserModel;

		private INow _now;

		private MailAttachmentOwnedSkins _ownedSkins;

		private bool _hasExpirationTimer;

		private bool? _isIndicatorActive;

		public MailDialogListMailViewUpdater Init(MailModel mail, MailDialogModel dialogModel, MailDialogListItemView view, MailViewDescriptions mailViewDescriptions, RegionUserModel regionUserModel, MailAttachmentOwnedSkins ownedSkins, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateExpirationTimer()
		{
		}

		private void UpdateStatus()
		{
		}

		private void UpdateIndicator()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
