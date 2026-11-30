using Core.Updater;
using Game.Global.Clan;
using Game.Global.Localization;
using UnityEngine.Localization;

namespace Game.Battle.ClanBattle.ClanProtectingInfo
{
	public class ClanProtectingInfoDialogViewUpdater : IUpdater
	{
		private readonly ClanProtectingInfoDialogModel _model;

		private readonly ClanProtectingInfoDialogView _view;

		private readonly ClanLocalization _clanLocalization;

		private readonly string _notEnoughMoneyColor;

		private readonly string _enoughMoneyColor;

		private static readonly float _profitPeriodsPerHour;

		private LocalizedString _conquestButtonLocalize;

		public ClanProtectingInfoDialogViewUpdater(ClanProtectingInfoDialogModel model, ClanProtectingInfoDialogView view, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		private void SetConquestButtonLocalize(LocalizedString localize)
		{
		}
	}
}
