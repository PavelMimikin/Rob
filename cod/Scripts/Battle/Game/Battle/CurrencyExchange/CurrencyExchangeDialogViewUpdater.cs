using System;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using UI;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogViewUpdater : IUpdater
	{
		private readonly CurrencyExchangeDialogModel _dialogModel;

		private readonly CurrencyExchangeDialogView _dialogView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly CurrencyExchangeKeys _currencyExchangeKeys;

		private CurrencyExchangeDialogView.Availability? _availabilityState;

		private int? _hintAmount;

		public CurrencyExchangeDialogViewUpdater(BattleModel battleModel, CurrencyExchangeDialogView dialogView, INow now, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}

		private void UpdateBuyTab(CurrencyExchangeDialogView.Availability availabilityState)
		{
		}

		private void UpdateSellTab(CurrencyExchangeDialogView.Availability availabilityState)
		{
		}

		private void UpdateAvailableState(CurrencyExchangeDialogView.Availability availabilityState)
		{
		}

		private void UpdateAmountInputField()
		{
		}

		private void UpdateAmountAvailability()
		{
		}

		private void UpdateRate()
		{
		}

		private static void SetTimer(TextLabel<TimeSpan> timerText, long timerMs)
		{
		}
	}
}
