using Core.Updater;

namespace Game.Global.TooltipMini
{
	public class CloseTooltipMiniInputUpdater : IUpdater
	{
		private readonly TooltipMiniModel _tooltipModel;

		private readonly SlotTooltipMiniView _tooltipView;

		private readonly InputActions _inputActions;

		public CloseTooltipMiniInputUpdater(TooltipMiniModel tooltipModel, SlotTooltipMiniView tooltipView, InputActions inputActions)
		{
		}

		public void Update()
		{
		}
	}
}
