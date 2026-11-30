using System;
using Game.Global.SkinCenter.UI.Views;
using UI;
using UnityEngine;

namespace Game.Global.UI.SkinCenter
{
	public class TouchSkinCenterDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public SkinCenterDialogView BaseView { get; private set; }

		[field: SerializeField]
		public ClickButtonView CloseButton { get; private set; }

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
