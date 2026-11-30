using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Locations;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.Map
{
	internal class MapDialogUpdater : IUpdater
	{
		private readonly CompositeUpdater _updaters;

		public MapDialogUpdater(InputHandlersManager inputHandlersManager, DeviceModel deviceModel, IRegisterDisposable disposable, BattleModel battleModel, BattleScreenContent battleScreenContent, Transform canvasParent, InputActions inputActions, GlobalModel globalModel, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}
	}
}
