using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.PlayerContextMenu.Enums;
using Game.Battle.PlayerContextMenu.InputHandlers;
using Game.Common;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Global.ContextActions;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.PlayerContextMenu.Updaters
{
	public class PlayerContextMenuUpdater : IUpdater
	{
		private readonly IRegisterDisposable _disposable;

		private IUpdater _updater;

		private readonly SectorInputModel _sectorInputModel;

		private readonly PlayerContextMenuActions _playerContextMenuActions;

		private readonly RealmBattleStateModel _battleStateModel;

		private readonly BattleModel _battleModel;

		private readonly ClanModel _clanModel;

		private readonly GeneralContextActionRules _contextActionRules;

		public PlayerContextMenuUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, InputHandlersManager inputHandlersManager, Transform canvasParent, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		private bool GetButtonActive(ContextMenuButtonType button)
		{
			return false;
		}

		private bool GetIsPartyActive()
		{
			return false;
		}

		private bool GetIsClanActive()
		{
			return false;
		}

		public void Update()
		{
		}
	}
}
