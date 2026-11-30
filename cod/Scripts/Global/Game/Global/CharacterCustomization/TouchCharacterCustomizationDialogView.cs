using System;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI.SkinCenter;
using UI;
using UnityEngine;

namespace Game.Global.CharacterCustomization
{
	public class TouchCharacterCustomizationDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CharacterCustomizationDialogView BaseView { get; private set; }

		[field: SerializeField]
		public ClickButtonView ExitButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView SettingsButton { get; private set; }

		[field: SerializeField]
		public SkinCenterSingleTabView ToggleColorButton { get; private set; }

		[field: SerializeField]
		public SkinCenterSingleTabView PrimaryColorButton { get; private set; }

		[field: SerializeField]
		public SkinCenterSingleTabView SecondaryColorButton { get; private set; }

		[field: SerializeField]
		public SkinCenterSingleTabView ThirdColorButton { get; private set; }

		public ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView> GetColorPickerViewData()
		{
			return default(ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView>);
		}
	}
}
