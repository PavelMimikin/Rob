using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Locations;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BarterDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, Transform dialogContainer, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, InputActions inputActions, InputHandlersManager inputHandlersManager, INow now, LocationScreenViewModel locationScreenViewModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
