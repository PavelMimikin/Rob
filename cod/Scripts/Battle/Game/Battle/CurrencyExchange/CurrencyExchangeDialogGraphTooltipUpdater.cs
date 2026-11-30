using System.Collections.Generic;
using Core.Updater;
using UI;
using UnityEngine;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogGraphTooltipUpdater : IUpdater
	{
		private readonly CurrencyExchangeDialogModel _dialogModel;

		private readonly UiGraphView _graphView;

		private readonly UiGraphTooltipView _tooltipView;

		private readonly List<UiGraphLineView.Point> _points;

		private bool _isActive;

		private bool _isBuying;

		private int _hoverIndex;

		public CurrencyExchangeDialogGraphTooltipUpdater(CurrencyExchangeDialogModel dialogModel, UiGraphView graphView, List<UiGraphLineView.Point> points)
		{
		}

		public void Update()
		{
		}

		private bool TryGetHoverPoint(out Vector2 position, out int hoverIndex)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			position = default(Vector2);
			hoverIndex = default(int);
			return false;
		}
	}
}
