using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.Prison
{
	public class PrisonAccusationDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly PrisonAccusationDialogModel _dialogModel;

		private readonly PrisonAccusationView _dialogView;

		public PrisonAccusationDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, RectTransform dialogContainer, InputHandlersManager inputHandlersManager, InputActions inputActions, IRoomConnections roomConnections, UpdaterPool updaterPool, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
