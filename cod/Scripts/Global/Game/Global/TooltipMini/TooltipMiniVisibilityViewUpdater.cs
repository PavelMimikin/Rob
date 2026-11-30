using Core.Updater;
using Game.Shared.Models;

namespace Game.Global.TooltipMini
{
	public class TooltipMiniVisibilityViewUpdater : IUpdater
	{
		private readonly SlotTooltipMiniView _tooltipView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly TooltipMiniModel _tooltipModel;

		private bool _isOpen;

		public TooltipMiniVisibilityViewUpdater(SlotTooltipMiniView tooltipView, GlobalUISoundModel uiSoundModel, TooltipMiniModel tooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}
