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

namespace Game.Battle.EntityModel.PersonalRepository
{
	public class PersonalRepositoryDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IDisposable _messageDisposableContent;

		private IDisposable _disposableContent;

		public PersonalRepositoryDialogUpdater Init(CurrentInventoryModel.PersonalRepository currentInventoryModel, GlobalModel globalModel, InteractRaycastModel interactRaycastModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, BattleModel battleModel, InputActions.BattleActions actions, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable)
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
