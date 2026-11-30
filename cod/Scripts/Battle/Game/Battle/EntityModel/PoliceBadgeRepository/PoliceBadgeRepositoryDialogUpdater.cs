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

namespace Game.Battle.EntityModel.PoliceBadgeRepository
{
	public class PoliceBadgeRepositoryDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IDisposable _disposableContent;

		private IDisposable _messageDisposableContent;

		public PoliceBadgeRepositoryDialogUpdater Init(CurrentInventoryModel.PoliceBadgeRepository currentInventoryModel, GlobalModel globalModel, InteractRaycastModel interactRaycastModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, BattleModel battleModel, InputActions.BattleActions actions, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable)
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
