using Core.Updater;
using Game.Global.Codex.Models;
using Game.Global.Mail.Models;
using Game.Global.Reputation;
using Game.Global.Ui.SideMenu.Dialog;

namespace Game.Global.UI.SideMenu.Dialog.Updaters;

public class SideMenuNotificationsModelUpdater : IUpdater
{
	private readonly SideMenuDialogScreenModel _dialogModel;

	private readonly ClientCodexModel _clientCodexModel;

	private readonly ReputationNewAwardModel _reputationNewAwardModel;

	private readonly MailIndicationModel _mailIndicationModel;

	private (int unlocked, int viewed) _hintsCount;

	public SideMenuNotificationsModelUpdater(SideMenuDialogScreenModel dialogModel, ClientCodexModel clientCodexModel, ReputationNewAwardModel reputationNewAwardModel, MailIndicationModel mailIndicationModel)
	{
	}

	public void Update()
	{
	}
}
