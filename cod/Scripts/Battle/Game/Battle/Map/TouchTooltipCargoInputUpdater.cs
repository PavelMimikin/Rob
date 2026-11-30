using Core.Updater;
using Game.Global.UI.Tooltip;

namespace Game.Battle.Map
{
	public class TouchTooltipCargoInputUpdater : IUpdater
	{
		private readonly PointerButtonsCargoModel _pointerButtonsCargoModel;

		private readonly TooltipModel _tooltipModel;

		private const float _tooltipPressTime = 0.25f;

		public TouchTooltipCargoInputUpdater(PointerButtonsCargoModel pointerButtonsCargoModel, TooltipModel tooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}
