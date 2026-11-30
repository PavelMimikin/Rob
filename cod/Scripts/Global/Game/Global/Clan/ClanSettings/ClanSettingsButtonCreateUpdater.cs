using Core.Updater;
using Game.Global.Clan.Model;
using UI;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsButtonCreateUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly ClanModel _clanModel;

		private readonly ICoinsReadonlyModel _coinsModel;

		private readonly ClanSettingsDialogView _dialogView;

		private readonly Text<Money, string> _createText;

		private bool _enoughMoney;

		private bool _isInteractable;

		public ClanSettingsButtonCreateUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, ICoinsReadonlyModel coinsModel, ClanSettingsDialogView dialogView, ClanLocalization clanLocalization)
		{
		}

		private string GetCreateClanConfirmationButtonColorCode(bool isEnough)
		{
			return null;
		}

		public void Update()
		{
		}
	}
}
