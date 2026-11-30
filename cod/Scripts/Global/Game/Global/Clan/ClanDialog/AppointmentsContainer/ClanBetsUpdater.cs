using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Clan.ViewDescriptions;
using Game.UI;

namespace Game.Global.Clan.ClanDialog.AppointmentsContainer
{
	public class ClanBetsUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly ClickableItemsModel<ProtectionContext> _clickableModel;

		private readonly ClanAppointmentsContainer _view;

		private readonly PooledLoadedComponentContent<ClanBetLineView> _clanBetLineView;

		private readonly Dictionary<ProtectionContext, IDisposableContent<ClanBetLineView>> _views;

		private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectTypeViewDescriptions;

		private readonly ClanBattleCompetitorsTeamsSizeViewDescriptions _clanBattleCompetitorsTeamsSizeViewDescriptions;

		public ClanBetsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClickableItemsModel<ProtectionContext> clickableModel, ClanAppointmentsContainer view, PooledLoadedComponentContent<ClanBetLineView> clanBetLineView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private IDisposableContent<ClanBetLineView> AddView(ProtectionContext protectionContext)
		{
			return null;
		}

		private void RemoveView(ProtectionContext protectionContext)
		{
		}

		private void UpdateView(ClanBattleBetModel betModel, ProtectionContext protectionContext, ClanBetLineView view)
		{
		}
	}
}
