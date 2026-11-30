using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Ui;

namespace Game.Battle.LootDialog.Updaters
{
	public class LootDialogTimerUpdater : UpdaterPoolItem, IUpdater
	{
		private INow _now;

		private MinSecTimerView _timerView;

		private long _endTs;

		public LootDialogTimerUpdater Init(INow now, MinSecTimerView timerView, long endTs)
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
