using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Game.Global.UI.Tooltip;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipFindButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		private ItemTooltipView _itemTooltipView;

		private UnlockRequirementItemPositionModel _unlockRequirementItemPositionModel;

		private ITooltipContext _tooltipContext;

		public TooltipFindButtonUpdater Init(TooltipModel tooltipModel, ItemTooltipView itemTooltipView, UnlockRequirementItemPositionModel unlockRequirementItemPositionModel)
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
