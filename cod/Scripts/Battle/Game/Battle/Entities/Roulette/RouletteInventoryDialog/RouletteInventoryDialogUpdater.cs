using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Models.Models.InteractRaycast;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog
{
	public class RouletteInventoryDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IDisposable _disposableContent;

		public RouletteInventoryDialogUpdater Init(CurrentInventoryModel.RouletteInventory currentInventoryModel, InputActions inputActions, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, BattleModel battleModel, InputActions.BattleActions actions, PlayerEntityModel player, Camera uiCamera, List<IUpdater> mainInputUpdaters, IRoomConnection roomConnection, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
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
