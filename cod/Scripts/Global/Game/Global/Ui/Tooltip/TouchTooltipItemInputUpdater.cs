using Core.Updater;

namespace Game.Global.UI.Tooltip
{
	public class TouchTooltipItemInputUpdater : IUpdater
	{
		private readonly PointerButtonsItemModel _pointerButtonsItemModel;

		private readonly TooltipModel _tooltipModel;

		private const float _tooltipPressTime = 0.25f;

		public TouchTooltipItemInputUpdater(PointerButtonsItemModel pointerButtonsItemModel, TooltipModel tooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}
