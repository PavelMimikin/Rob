using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.Reputation
{
	public class BattleReputationDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public BattleReputationDialogUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, BattleScreenContent battleScreenContent, BattleModel battleModel, IRoomConnections roomConnections, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
