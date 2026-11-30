using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Battle.CopSalary
{
	public class CopSalaryDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IDisposable _copSalaryDisposableContent;

		public CopSalaryDialogUpdater Init(CurrentInventoryModel.CopSalary currentInventoryModel, InputActions inputActions, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, BattleModel battleModel, InputActions.BattleActions actions, PersonalNotificationModel notificationModel, PlayerEntityModel player, Camera uiCamera, IRegisterDisposable registerDisposable)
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
