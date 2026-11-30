using System;
using Core;
using Core.Updater;
using Game.Common;
using Game.Shared;
using Inputs;
using Models.Models.Coins;
using Network.Connections;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanDialogUpdater : IUpdater
	{
		private readonly CompositeUpdater _updaters;

		public ClanDialogUpdater(GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable, Transform dialogContainer, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, NetworkStatusModel networkStatusModel, ICoinsReadonlyModel coinsModel, CoinsAccessModel coinsAccessModel, Func<bool> hasActiveVehicle)
		{
		}

		public void Update()
		{
		}
	}
}
