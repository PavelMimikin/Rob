using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using Game.Shared.Models.Screens;

namespace Game.Global.Clan.ClanDialog.Updater
{
	internal class ClanCloseDialogOnInvalidBattleEnteringUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly ScreenModel _dialogModel;

		private readonly ProtectionContext _protectionContext;

		private readonly ClanLocalization _clanLocalization;

		private bool _isTriggered;

		private readonly PartyLocalization _partyLocalization;

		public ClanCloseDialogOnInvalidBattleEnteringUpdater(GlobalModel globalModel, ScreenModel dialogModel, GlobalScreenContent globalScreenContent, ProtectionContext protectionContext)
		{
		}

		public void Update()
		{
		}
	}
}
