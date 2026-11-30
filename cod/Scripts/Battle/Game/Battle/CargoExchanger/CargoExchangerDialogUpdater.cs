using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.CargoExchanger
{
	public class CargoExchangerDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CargoExchangerDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, Transform dialogContainer, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, InputActions inputActions, InputHandlersManager inputHandlersManager, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
