using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Now;
using UI;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogDailyGraphUpdater : IUpdater
	{
		private const int _verticalMaxValue = 1600000;

		private const int _verticalSegments = 6;

		private const long _verticalInterval = 266666L;

		private const long _horizontalInterval = 3600000L;

		private const long _horizontalLabelInterval = 14400000L;

		private readonly CurrencyExchangeDialogModel _dialogModel;

		private readonly UiGraphView _graphView;

		private readonly INow _now;

		private readonly List<UiGraphLineView.Point> _points;

		private readonly List<UiGraphGridView.AxisLabel> _labels;

		private readonly IUpdater _updater;

		private bool _isActive;

		private bool _isBuying;

		private int _ratesCount;

		private long _gridStartTs;

		private long _gridEndTs;

		public CurrencyExchangeDialogDailyGraphUpdater(CurrencyExchangeDialogModel dialogModel, CurrencyExchangeDialogView dialogView, INow now)
		{
		}

		public void Update()
		{
		}

		private void UpdateRates(bool isBuying)
		{
		}
	}
}
