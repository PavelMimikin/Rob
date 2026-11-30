using System.Collections.Generic;
using Core;
using Game.Global.BattlePass;
using Game.Global.SkinCenter.View;
using Game.Global.UI.Camera;
using Game.Global.UI.SkinCenter;
using Game.Global.UI.SliceScroll;
using Models.References.Emotion;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterDialogView : MonoBehaviour
	{
		[field: Header("Header")]
		[field: SerializeField]
		public SkinCenterContainerView Header { get; private set; }

		[field: SerializeField]
		public List<ChosenTabView<SkinCenterNavigationTabs>> NavigationTabs { get; private set; }

		[field: SerializeField]
		public List<GameObject> CoinsLockedViews { get; private set; }

		[field: SerializeField]
		public List<GameObject> PacksLockedViews { get; private set; }

		[field: SerializeField]
		public List<GameObject> BattlePassLockedViews { get; private set; }

		[field: SerializeField]
		public SkinCenterBreadcrumbView Breadcrumb { get; private set; }

		[field: Header("Info")]
		[field: SerializeField]
		public SkinCenterInfoView Info { get; private set; }

		[field: Header("Requirements")]
		[field: SerializeField]
		public SkinCenterDialogRequirementsView Requirements { get; private set; }

		[field: Header("Contexts")]
		[field: SerializeField]
		public ScrollWithStickyHeadersView ScrollWithStickyHeadersView { get; private set; }

		[field: SerializeField]
		public SliceScrollView SlicedScrollView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ScrollPositionByTabsState> PositionState { get; private set; }

		[field: Header("Colors")]
		[field: SerializeField]
		public SkinCenterContainerView PrimaryColorContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView SecondaryColorContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView TertiaryColorContainer { get; private set; }

		[field: Header("Gender")]
		[field: SerializeField]
		public SkinCenterGenderToggleSwitchView GenderToggleSwitch { get; private set; }

		[field: Header("Side Tabs")]
		[field: SerializeField]
		public SkinCenterContainerView AppearanceSideTabs { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView ClothesSideTabs { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView FAppearanceSideTabs { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView FClothesSideTabs { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView EmotionsSideTabs { get; private set; }

		[field: SerializeField]
		public List<ChosenTabView<IdentifiedProperty<CharacterTabDescription>>> CharacterTabs { get; private set; }

		[field: SerializeField]
		public List<ChosenTabView<IdentifiedProperty<EmotionSlotDescription>>> EmotionsTabs { get; private set; }

		[field: Header("Coins")]
		[field: SerializeField]
		public SkinCenterContainerView CoinsContainer { get; private set; }

		[field: SerializeField]
		public RectTransform CoinsPackContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterShopPacksView ShopPacksView { get; private set; }

		[field: SerializeField]
		public BattlePassBannerView BattlePassBannerView { get; private set; }

		[field: SerializeField]
		public BattlePassRewardsView BattlePassRewardsView { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView LoadingIndicator { get; private set; }

		[field: SerializeField]
		public CameraDragInputView DragInputView { get; private set; }

		[field: SerializeField]
		public CameraClickInputView ClickInputView { get; private set; }

		[field: SerializeField]
		public CameraHoverInputView HoverInputView { get; private set; }

		[field: Header("Arrow")]
		[field: SerializeField]
		public SkinCenterArrowsView ArrowsView { get; private set; }

		[field: SerializeField]
		public ToggleStateView MaskToggleView { get; private set; }
	}
}
