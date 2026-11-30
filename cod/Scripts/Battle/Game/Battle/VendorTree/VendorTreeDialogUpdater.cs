using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Inputs;
using Models.References;
using Network.Connections;

namespace Game.Battle.VendorTree
{
	public class VendorTreeDialogUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public VendorTreeDialogUpdater(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, InputActions inputActions, IRoomConnections roomConnections, BattleScreenContent battleScreenContent, UiContainersView uiContainersView, InputHandlersManager inputHandlersManager, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
