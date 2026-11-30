using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IDisposable _disposableContent;

		private BattleModel _battleModel;

		private InventoryDialogModel _inventoryDialogModel;

		public InventoryDialogUpdater Init(GlobalModel globalModel, BattleModel battleModel, Camera uiCamera, InputActions inputActions, Transform canvasParent, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, List<IUpdater> mainInputUpdaters, ItemTooltipView tooltipView, UpdaterPool updaterPool, IRegisterDisposable disposable)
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
