using Core;
using Core.Updater;
using Game.Common;
using Game.UI;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsEmblemsDialogUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public ClanSettingsEmblemsDialogUpdater(ClanSettingsDialogModel dialogModel, ClanSettingsDialogView dialogView, ClickableItemsModel<int> emblemClickableItemsModel, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, int emblemsPerPage)
		{
		}

		public void Update()
		{
		}
	}
}
