using System.Collections.Generic;
using Core;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI.Camera;
using Game.Global.UI.SkinCenter;
using Game.Global.UI.SliceScroll;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.CharacterCustomization
{
	public class CharacterCustomizationDialogView : MonoBehaviour
	{
		public enum ConfirmButtonState
		{
			Default = 0,
			Loading = 1
		}

		[field: Header("Header")]
		[field: SerializeField]
		public SkinCenterContainerView Header { get; private set; }

		[field: SerializeField]
		public SkinCenterBreadcrumbView Breadcrumb { get; private set; }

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
		public SkinCenterContainerView FAppearanceSideTabs { get; private set; }

		[field: SerializeField]
		public List<ChosenTabView<IdentifiedProperty<CharacterTabDescription>>> CharacterTabs { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView LoadingIndicator { get; private set; }

		[field: SerializeField]
		public CameraDragInputView DragInputView { get; private set; }

		[field: SerializeField]
		public CameraClickInputView ClickInputView { get; private set; }

		[field: SerializeField]
		public CameraHoverInputView HoverInputView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Confirm { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConfirmButtonState> ConfirmState { get; private set; }

		[field: SerializeField]
		public GameObject InputBlocker { get; private set; }
	}
}
