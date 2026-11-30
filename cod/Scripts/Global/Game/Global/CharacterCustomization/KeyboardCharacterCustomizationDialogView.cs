using System;
using Game.Global.SkinCenter.UI.Views;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.CharacterCustomization
{
	public class KeyboardCharacterCustomizationDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CharacterCustomizationDialogView CharacterCustomizationDialogView { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView ColorContainer { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent PrimaryColorTitle { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent SecondaryColorTitle { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent TertiaryColorTitle { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ExitCompositeButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SettingsCompositeButton { get; private set; }

		public ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, LocalizeStringEvent, LocalizeStringEvent, LocalizeStringEvent> GetColorPickerViewData()
		{
			return default(ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, LocalizeStringEvent, LocalizeStringEvent, LocalizeStringEvent>);
		}
	}
}
