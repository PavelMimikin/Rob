using Core.Pool;
using Core.Updater;
using Game.Global.TooltipMini;

namespace Game.Battle.Inventory
{
	public class KeyboardHoverableSlotsUpdater : UpdaterPoolItem, IUpdater
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private TooltipMiniModel _tooltipModel;

		private InventoryModels _inventoryModels;

		private IItemMoveContext _hoveredContext;

		public KeyboardHoverableSlotsUpdater Init(InventoryModels inventoryModels, BattleModel battleModel, TooltipMiniModel tooltipModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void ClearHoveredTooltip()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
