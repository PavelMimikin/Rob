using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryUIUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public InventoryUIUpdater Init(GlobalModel globalModel, BattleModel battleModel, int inventoryEntityId, CurrentInventoryModel currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, InventoryUiView inventoryUiView, ItemTooltipView tooltipView, Transform canvasParent, InputActions inputActions, Camera uiCamera, IRegisterDisposable disposable)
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
