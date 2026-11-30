using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.Entities.Building
{
	public class CopEquipDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CopEquipDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, Transform dialogContainer, IRoomConnections roomConnections, InputActions inputActions, InputHandlersManager inputHandlersManager, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
