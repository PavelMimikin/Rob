using Core.Pool;
using Core.Updater;

namespace Game.Global.UI.Tooltip
{
	public class CloseTooltipInputUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		private ItemTooltipView _tooltipView;

		private InputActions _inputActions;

		public CloseTooltipInputUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, InputActions inputActions)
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
