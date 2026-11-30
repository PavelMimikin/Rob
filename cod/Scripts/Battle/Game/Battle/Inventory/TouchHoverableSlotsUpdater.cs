using Core.Updater;
using Game.Global.TooltipMini;

namespace Game.Battle.Inventory
{
	public class TouchHoverableSlotsUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TooltipMiniModel _tooltipModel;

		private readonly InventoryModels _inventoryModels;

		public TouchHoverableSlotsUpdater(InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel, TooltipMiniModel tooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}
