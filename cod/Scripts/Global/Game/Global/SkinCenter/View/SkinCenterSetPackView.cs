using System;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.SkinCenter.View
{
	public class SkinCenterSetPackView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<TimeSpan> Timer { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ShopPackTimerState> TimerState { get; private set; }

		[field: SerializeField]
		public RectTransform Container { get; private set; }

		[field: SerializeField]
		public PointerButtonView TooltipView { get; private set; }

		[field: SerializeField]
		public RectTransform TooltipContainer { get; private set; }
	}
}
