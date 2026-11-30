using Core;
using Core.Updater;
using Game.Shared.Models;

namespace Game.Global.TooltipMini
{
	public class TooltipMiniViewUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public TooltipMiniViewUpdater(SlotTooltipMiniView tooltipView, GlobalUISoundModel uiSoundModel, TooltipMiniModel tooltipModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
