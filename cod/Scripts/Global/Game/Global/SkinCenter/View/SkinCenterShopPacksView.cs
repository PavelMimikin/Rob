using System;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.SkinCenter.View
{
	public class SkinCenterShopPacksView : MonoBehaviour
	{
		private enum TimerVisibility
		{
			Shown = 0,
			Hidden = 1
		}

		private const int _shopPacksState = 0;

		private const int _packPreviewState = 1;

		[Header("---Common---")]
		[SerializeField]
		private StateGroup _stateView;

		[SerializeField]
		private EnumStateElement<TimerVisibility> _timerVisibility;

		[field: Header("---Shop Packs---")]
		[field: SerializeField]
		public RectTransform ShopPacksContainer { get; private set; }

		[field: SerializeField]
		public ScrollRect ShopPacksScrollRect { get; private set; }

		[field: SerializeField]
		public Transform ShopPacksContentContainer { get; private set; }

		[field: SerializeField]
		public GameObject SelectedPackInfo { get; private set; }

		[field: Space]
		[field: SerializeField]
		public TextLabel<TimeSpan> SelectedPackTimer { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ShopPackTimerState> SelectedPackTimerState { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent HeaderSelectedPack { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent DescriptionSelectedPack { get; private set; }

		[field: Space]
		[field: SerializeField]
		public Image Background { get; private set; }

		[field: SerializeField]
		public LoadingView LoadingView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView GetPackInfoButton { get; private set; }

		[field: Header("---Preview Pack---")]
		[field: SerializeField]
		public RectTransform PackPreviewContainer { get; private set; }

		[field: SerializeField]
		public ScrollRect PackPreviewScrollRect { get; private set; }

		[field: SerializeField]
		public Transform PackPreviewContentContainer { get; private set; }

		[field: Space]
		[field: SerializeField]
		public TextLabel<TimeSpan> OpenedPackTimer { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ShopPackTimerState> OpenedPackTimerState { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent HeaderOpenedPack { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent DescriptionOpenedPack { get; private set; }

		[field: Space]
		[field: SerializeField]
		public LocalizeStringEvent HeaderSelectedItem { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent DescriptionSelectedItem { get; private set; }

		[field: SerializeField]
		public EnumStateElement<RarityItem> RarityItem { get; private set; }

		[field: SerializeField]
		public EnumStateElement<SkinCenterCosmeticPlateState> CosmeticPlate { get; private set; }

		[field: SerializeField]
		public PointerButtonView CosmeticTooltipButton { get; private set; }

		[field: SerializeField]
		public SkinCenterGenderToggleSwitchView GenderToggleSwitch { get; private set; }

		[field: SerializeField]
		public SkinCenterArrowsView ArrowsView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView BuyButton { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent BuyButtonTextLabel { get; private set; }

		public void ShowShopPacks()
		{
		}

		public void ShowPackPreview()
		{
		}

		public void ShowPackTimer()
		{
		}

		public void HidePackTimer()
		{
		}
	}
}
