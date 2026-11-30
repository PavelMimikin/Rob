using System;
using Game.Global.SkinCenter.View;
using Game.Global.UI.Carousel;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.MainMenu.ShopPacks
{
	public class MainMenuShopPacksWidgetView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _timer;

		[field: SerializeField]
		public ClickButtonView Button { get; private set; }

		[field: SerializeField]
		public CarouselView Carousel { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> Timer { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ShopPackTimerState> TimerState { get; private set; }

		public void SetTimerVisible(bool isVisible)
		{
		}
	}
}
