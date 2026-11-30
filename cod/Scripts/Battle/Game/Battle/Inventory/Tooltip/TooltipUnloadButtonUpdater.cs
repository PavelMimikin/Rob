using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global.UI;
using Game.Global.UI.Tooltip;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipUnloadButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		private ItemTooltipView _tooltipView;

		private PlayerEntityModel _playerEntityModel;

		private ITooltipContext _tooltipContext;

		public TooltipUnloadButtonUpdater Init(TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, ItemTooltipView tooltipView)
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
