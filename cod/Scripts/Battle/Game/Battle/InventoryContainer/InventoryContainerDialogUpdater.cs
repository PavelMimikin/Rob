using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.InventoryContainer
{
	public class InventoryContainerDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly List<IUpdater> _mainInputUpdaters;

		private GlobalModel _globalModel;

		private BattleModel _battleModel;

		private InputHandlersManager _inputHandlersManager;

		private IInputHandler _inputHandler;

		public InventoryContainerDialogUpdater Init(GlobalModel globalModel, BattleModel battleModel, InteractRaycastModel interactRaycastModel, InputActions inputActions, UpdaterPool updaterPool, InputHandlersManager inputHandlersManager, Transform canvasParent, Camera uiCamera, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, GlobalScreenContent globalScreenContent, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
