using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Shared;
using Game.UI;

namespace Game.Global.Clan.ClanDialog.AppointmentsContainer
{
	public class ClanShowdownsUpdater : IUpdater
	{
		private const string _buttonTextDateFormat = "mm:ss";

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly ClickableItemsModel<ProtectionContext> _clickableModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly ClanDialogModel _dialogModel;

		private readonly ClanAppointmentsContainer _view;

		private readonly PooledLoadedComponentContent<ClanShowdownLineView> _clanShowdownLineView;

		private readonly Dictionary<ProtectionContext, IDisposableContent<ClanShowdownLineView>> _views;

		public ClanShowdownsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClickableItemsModel<ProtectionContext> clickableModel, NetworkStatusModel networkStatusModel, ClanDialogModel dialogModel, ClanAppointmentsContainer view, PooledLoadedComponentContent<ClanShowdownLineView> clanShowdownLineView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private IDisposableContent<ClanShowdownLineView> AddView(ProtectionContext protectionContext)
		{
			return null;
		}

		private void RemoveView(ProtectionContext protectionContext)
		{
		}

		private void UpdateView(ClanBattleAppointmentModel appointmentModel, ProtectionContext protectionContext, ClanShowdownLineView view)
		{
		}

		private static ClanShowdownLineView.VisibleState GetVisibleState(long startTs, long now, long preparePhaseEndTs)
		{
			return ClanShowdownLineView.VisibleState.Timer;
		}
	}
}
