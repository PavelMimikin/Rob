using System.Collections.Generic;
using Core.Updater;
using Game.Global.Models;
using UI;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogFullTimeGraphUpdater : IUpdater
	{
		private const int _verticalMaxValue = 1600000;

		private const int _verticalSegments = 6;

		private const long _verticalInterval = 266666L;

		private const long _horizontalInterval = 14400000L;

		private const long _horizontalLabelInterval = 86400000L;

		private readonly CurrencyExchangeDialogModel _dialogModel;

		private readonly UiGraphView _graphView;

		private readonly List<UiGraphLineView.Point> _points;

		private readonly List<UiGraphGridView.AxisLabel> _labels;

		private readonly IUpdater _updater;

		private readonly long _gridStartTs;

		private readonly long _gridEndTs;

		private bool _isActive;

		private bool _isBuying;

		private int _ratesCount;

		public CurrencyExchangeDialogFullTimeGraphUpdater(CurrencyExchangeDialogModel dialogModel, CurrencyExchangeDialogView dialogView, RegionUserModel regionUserModel)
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
