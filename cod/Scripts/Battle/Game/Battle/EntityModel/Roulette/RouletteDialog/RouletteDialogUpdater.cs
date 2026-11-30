using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Game.Locations;
using Inputs;
using Network.Connections;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public RouletteDialogUpdater(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, InputActions inputActions, IRoomConnections roomConnections, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UiContainersView uiContainersView, InputHandlersManager inputHandlersManager, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
