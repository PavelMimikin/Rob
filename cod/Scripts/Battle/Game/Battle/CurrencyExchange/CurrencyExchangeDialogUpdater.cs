using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CurrencyExchangeDialogUpdater(GlobalModel globalModel, BattleModel battleModel, UpdaterPool updaterPool, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, Transform dialogContainer, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, InputActions inputActions, InputHandlersManager inputHandlersManager, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
