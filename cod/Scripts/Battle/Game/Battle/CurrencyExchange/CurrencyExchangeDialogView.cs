using System;
using System.Collections.Generic;
using Game.Global;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogView : MonoBehaviour
	{
		public enum Tab
		{
			Buy = 0,
			Sell = 1
		}

		public enum GraphTab
		{
			Daily = 0,
			FullTime = 1
		}

		public enum Availability
		{
			Unavailable = 0,
			Available = 1
		}

		public enum Amount
		{
			None = 0,
			NotEnough = 1,
			Enough = 2
		}

		public enum RateTrend
		{
			None = 0,
			Rising = 1,
			Falling = 2
		}

		[field: Header("Header")]
		[field: SerializeField]
		public List<ChosenTabView<Tab>> NavigationTabs { get; private set; }

		[field: SerializeField]
		public RectTransform TooltipTransform { get; private set; }

		[field: SerializeField]
		public PointerButtonView TooltipButtonView { get; private set; }

		[field: Header("General")]
		[field: SerializeField]
		public EnumStateElement<Availability> AvailabilityState { get; private set; }

		[field: SerializeField]
		public EnumStateElement<Amount> AmountAvailabilityState { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> WaitUnlockTimer { get; private set; }

		[field: Header("Rate Graph")]
		[field: SerializeField]
		public EnumStateElement<RateTrend> RateTrendState { get; private set; }

		[field: SerializeField]
		public TextLabel<Money, Money> RateText { get; private set; }

		[field: SerializeField]
		public TextLabel<float> RatePercentageText { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> RateUpdateTimeText { get; private set; }

		[field: Space]
		[field: SerializeField]
		public List<ChosenTabView<GraphTab>> GraphTabs { get; private set; }

		[field: SerializeField]
		public UiGraphView DailyGraph { get; private set; }

		[field: SerializeField]
		public UiGraphView AllTimeGraph { get; private set; }

		[field: Header("Amount Input")]
		[field: SerializeField]
		public InputFieldView AmountInput { get; private set; }

		[field: SerializeField]
		public InputFieldCultureCurrencyView AmountInputValue { get; private set; }

		[field: SerializeField]
		public CompositeButtonView IncreaseAmountButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView DecreaseAmountButton { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI AmountHintText { get; private set; }

		[field: Header("Info Block")]
		[field: SerializeField]
		public TextLabel<Money> BalanceAmountText { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> CostAmountText { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> ProfitAmountText { get; private set; }

		[field: Header("Footer")]
		[field: SerializeField]
		public CompositeButtonView ConfirmButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }
	}
}
