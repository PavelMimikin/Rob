using Core.Updater;
using UI;

namespace Game.Global.UI.Tooltip
{
	public class KeyboardMouseItemTooltipInputUpdater : IUpdater
	{
		private readonly PointerButtonsItemModel _pointerButtonsItemModel;

		private readonly TooltipModel _tooltipModel;

		private PointerButtonView _view;

		public KeyboardMouseItemTooltipInputUpdater(PointerButtonsItemModel pointerButtonsItemModel, TooltipModel tooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}
