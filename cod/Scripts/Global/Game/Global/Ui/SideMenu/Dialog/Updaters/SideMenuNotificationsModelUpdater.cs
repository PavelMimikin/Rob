using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global.Codex.Models;
using Game.Global.Mail.Models;
using Game.Global.Reputation;
using Game.Global.Ui.SideMenu.Dialog;

namespace Game.Global.UI.SideMenu.Dialog.Updaters
{
	public class SideMenuNotificationsModelUpdater : IUpdater
	{
		private readonly SideMenuDialogScreenModel _dialogModel;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly ReputationNewAwardModel _reputationNewAwardModel;

		private readonly MailIndicationModel _mailIndicationModel;

		[TupleElementNames(new string[] { "unlocked", "viewed" })]
		private ValueTuple<int, int> _hintsCount;

		public SideMenuNotificationsModelUpdater(SideMenuDialogScreenModel dialogModel, ClientCodexModel clientCodexModel, ReputationNewAwardModel reputationNewAwardModel, MailIndicationModel mailIndicationModel)
		{
		}

		public void Update()
		{
		}
	}
}
