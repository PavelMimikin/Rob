using Core.Pool;
using Core.Updater;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;

namespace Game.Global.Ui
{
	public class TooltipVisibleViewUpdater : UpdaterPoolItem, IUpdater
	{
		private ItemTooltipView _tooltipView;

		private GlobalUISoundModel _uiSoundModel;

		private TooltipModel _tooltipModel;

		private bool _isOpen;

		private bool _isDescriptionOpen;

		private bool _isActionOpen;

		public TooltipVisibleViewUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, GlobalUISoundModel uiSoundModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
