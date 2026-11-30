using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Global.Clan.ClanBattleEnterDialog
{
	public class ClanBattleEnterDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly ClanModel _clanModel;

		private readonly ClanBattleEnterDialogModel _dialogModel;

		public ClanBattleEnterDialogUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager)
		{
		}

		public void Update()
		{
		}
	}
}
