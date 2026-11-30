using Game.Battle.Inventory;
using Game.Battle.ShopSplit;
using Game.Global.Inventory;
using Game.Global.UI.Tooltip;

namespace Game.Battle.UiUpdater
{
	public class BattleTooltipIntentionUpdater : TooltipIntentionUpdater
	{
		private InventorySelectedModel _inventorySelectedModel;

		private ShopSplitModel _shopSplitModel;

		private ItemSplitModel _itemSplitModel;

		public BattleTooltipIntentionUpdater Init(TooltipModel tooltipModel, InventoryModels inventoryModels)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}
	}
}
