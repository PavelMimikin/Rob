using Core.Pool;
using Core.Updater;
using Models.Models.MoneyWorkbenchModel;
using UI;
using UnityEngine.UI;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingTakeDepositButtonActivityUpdater : UpdaterPoolItem, IUpdater
	{
		private IMoneyWorkbenchModel _model;

		private CompositeButtonView _takeDepositButtonView;

		private Slider _depositSlider;

		private CompositeButtonView _conversionStartButtonView;

		private CompositeButtonView _conversionStopButtonView;

		public MoneyLaunderingTakeDepositButtonActivityUpdater Init(IMoneyWorkbenchModel model, MoneyLaunderingDialogView view)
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
