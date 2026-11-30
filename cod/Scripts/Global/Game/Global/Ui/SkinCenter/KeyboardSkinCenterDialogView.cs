using System;
using Game.Global.SkinCenter.UI.Views;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.UI.SkinCenter
{
	public class KeyboardSkinCenterDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public SkinCenterDialogView SkinCenterDialogView { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView ColorContainer { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent PrimaryColorTitle { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent SecondaryColorTitle { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent TertiaryColorTitle { get; private set; }

		[field: SerializeField]
		public CompositeButtonView BackHintCompositeButton { get; private set; }

		[field: SerializeField]
		public HoldPointerButtonView BackHint { get; private set; }

		public ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, LocalizeStringEvent, LocalizeStringEvent, LocalizeStringEvent> GetColorPickerViewData()
		{
			return default(ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, LocalizeStringEvent, LocalizeStringEvent, LocalizeStringEvent>);
		}
	}
}
