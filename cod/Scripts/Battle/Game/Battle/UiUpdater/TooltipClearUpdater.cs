using Core.Pool;
using Core.Updater;
using Game.Global.UI.Tooltip;

namespace Game.Battle.UiUpdater
{
	public class TooltipClearUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		public TooltipClearUpdater Init(TooltipModel tooltipModel)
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
