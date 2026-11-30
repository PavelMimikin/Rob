using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.SoundEmit;
using Game.Shared.Models;
using Inputs;
using Models.Models.InteractRaycast;
using UnityEngine;

namespace Game.Battle.LootDialog
{
	public class LootDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private InventoryDialogModel _inventoryDialogModel;

		private IDisposable _disposableContent;

		public LootDialogUpdater Init(CurrentInventoryModel.Loot currentInventoryModel, GlobalModel globalModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, SoundEmitter soundEmitter, BattleModel battleModel, InteractRaycastModel interactRaycastModel, InputActions.BattleActions actions, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void Close()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
