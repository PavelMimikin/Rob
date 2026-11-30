using Core.Pool;
using Core.Updater;
using Game.Global.UI.Tooltip;

namespace Game.Global.Inventory
{
	public class TooltipIntentionUpdater : UpdaterPoolItem, IUpdater
	{
		protected TooltipModel _tooltipModel;

		public TooltipIntentionUpdater Init(TooltipModel tooltipModel)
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
