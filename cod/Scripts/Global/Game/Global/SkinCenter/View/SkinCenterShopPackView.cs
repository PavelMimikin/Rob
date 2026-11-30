using System;
using Game.Global.UI;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.SkinCenter.View
{
	public class SkinCenterShopPackView : MonoBehaviour
	{
		public enum State
		{
			TimerOn = 0,
			TimerOff = 1,
			Purchased = 2
		}

		[SerializeField]
		private EnumStateElement<State> _stateView;

		[SerializeField]
		private TextMeshProUGUI _price;

		[SerializeField]
		private LocalizeStringEvent _header;

		[SerializeField]
		private Image _background;

		[field: SerializeField]
		public TextLabel<TimeSpan> Timer { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ShopPackTimerState> TimerState { get; private set; }

		[field: SerializeField]
		public ChosenCompositeButtonView ButtonView { get; private set; }

		[field: SerializeField]
		public LoadingView LoadingView { get; private set; }

		public void SetPrice(Money value)
		{
		}

		public void SetBackground(Sprite sprite)
		{
		}

		public void SetState(State state)
		{
		}

		public void SetHeader(LocalizedString header)
		{
		}
	}
}
