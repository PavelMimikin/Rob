using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Inventory;
using Game.Global.UI.Tooltip;
using Models.References;

namespace Game.Battle.Inventory
{
	public class ItemTooltipButtonsUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public ItemTooltipButtonsUpdater Init(BattleModeDescription battleModeDescription, CurrentInventoryModel currentInventoryModel, BattleModel battleModel, ItemTooltipView tooltipView, InventoryItemViewDescriptions inventoryItemViewDescriptions, UpdaterPool updaterPool, IRegisterDisposable disposable)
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
