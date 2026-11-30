using Core.Updater;
using Game.Global.UI.Tooltip;
using UI;

namespace Game.Battle.Map
{
	internal class KeyboardMouseCargoTooltipInputUpdater : IUpdater
	{
		private readonly PointerButtonsCargoModel _pointerButtonsCargoModel;

		private readonly TooltipModel _tooltipModel;

		private PointerButtonView _view;

		public KeyboardMouseCargoTooltipInputUpdater(PointerButtonsCargoModel pointerButtonsCargoModel, TooltipModel tooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}
