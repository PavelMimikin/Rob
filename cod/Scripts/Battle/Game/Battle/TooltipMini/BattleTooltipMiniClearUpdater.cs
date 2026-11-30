using Core.Pool;
using Core.Updater;
using Game.Global.TooltipMini;

namespace Game.Battle.TooltipMini
{
	public class BattleTooltipMiniClearUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipMiniModel _tooltipModel;

		public BattleTooltipMiniClearUpdater Init(TooltipMiniModel tooltipModel)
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
