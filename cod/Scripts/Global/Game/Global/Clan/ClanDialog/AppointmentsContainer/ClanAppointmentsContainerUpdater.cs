using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Shared;
using Game.UI;

namespace Game.Global.Clan.ClanDialog.AppointmentsContainer
{
	public class ClanAppointmentsContainerUpdater : IUpdater
	{
		private readonly ClanDialogModel _dialogModel;

		private readonly IUpdater _showdownsUpdater;

		private readonly IUpdater _betsUpdater;

		public ClanAppointmentsContainerUpdater(GlobalModel globalModel, ClanDialogModel dialogModel, ClanAppointmentsContainer view, ClickableItemsModel<ProtectionContext> showdownsClickableModel, ClickableItemsModel<ProtectionContext> betsClickableModel, GlobalScreenContent globalScreenContent, NetworkStatusModel networkStatusModel, PooledLoadedComponentContent<ClanShowdownLineView> clanShowdownLineView, PooledLoadedComponentContent<ClanBetLineView> clanBetLineView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
