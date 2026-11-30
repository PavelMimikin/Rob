using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Plot;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.Plot;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingProgressViewUpdater : UpdaterPoolItem, IUpdater
	{
		private MoneyLaunderingConversionView _view;

		private IMoneyWorkbenchModel _moneyWorkbenchModel;

		private PlotModel _plotModel;

		private long _period;

		private INow _now;

		private float _progress;

		private int _lastSeconds;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private const float _exp = 0.001f;

		public MoneyLaunderingProgressViewUpdater Init(MoneyLaunderingConversionView view, IMoneyWorkbenchModel moneyWorkbenchModel, PlotModel plotModel, ISetNow now, long period, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateTimeLabel(long remainingTimeMs)
		{
		}

		private void UpdateStepProgress(float progress)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
