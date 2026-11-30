using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.ClanBattle.ClanProtectingInfo
{
	public class ClanProtectingInfoDialogUpdater : IUpdater
	{
		private const int _schedulesCount = 3;

		private readonly IUpdater _updaters;

		public ClanProtectingInfoDialogUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}
	}
}
