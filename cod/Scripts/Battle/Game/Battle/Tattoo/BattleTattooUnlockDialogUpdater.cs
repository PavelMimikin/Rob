using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Locations;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Tattoo
{
	public class BattleTattooUnlockDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BattleTattooUnlockDialogUpdater(GlobalModel globalModel, BattleModel battleModel, IRoomConnection roomConnection, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, Transform canvasParent, InputHandlersManager inputHandlersManager, InputActions inputActions, LocationScreenViewModel locationScreenViewModel, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
