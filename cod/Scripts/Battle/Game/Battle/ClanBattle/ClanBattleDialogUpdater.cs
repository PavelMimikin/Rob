using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public ClanBattleDialogUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, InputActions.BattleActions inputActionsBattle, InputHandlersManager inputHandlersManager, Transform canvasParent, IRoomConnections roomConnections, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
