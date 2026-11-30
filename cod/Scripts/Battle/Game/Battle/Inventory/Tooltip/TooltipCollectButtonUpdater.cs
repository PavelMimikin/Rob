using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Game.Global.UI.Tooltip;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipCollectButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		private ItemTooltipView _itemTooltipView;

		private InventoryIntention _inventoryIntention;

		private CurrentInventoryModel _currentInventoryModel;

		private InventoryModels _inventoryModels;

		private IBattleEntitiesModel _battleEntitiesModel;

		private ITooltipContext _tooltipContext;

		public TooltipCollectButtonUpdater Init(TooltipModel tooltipModel, ItemTooltipView itemTooltipView, InventoryIntention inventoryIntention, CurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsActive(ITooltipContext tooltipContext)
		{
			return false;
		}

		private bool IsInteractable(ITooltipContext tooltipContext)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
