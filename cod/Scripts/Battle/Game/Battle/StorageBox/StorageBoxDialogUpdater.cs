using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Shared.Models;
using Inputs;
using Models.Models.InteractRaycast;
using UnityEngine;

namespace Game.Battle.StorageBox
{
	public class StorageBoxDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updater;

		private IDisposable _disposableContent;

		public StorageBoxDialogUpdater Init(CurrentInventoryModel.StorageBox currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, InputActions.BattleActions actions, InteractRaycastModel interactRaycastModel, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable)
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
