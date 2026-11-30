using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.Tattoo.Dialog.Elements
{
	public class TattooUnlockAnimationSubdialogView : MonoBehaviour
	{
		[field: SerializeField]
		public ClickButtonView[] CloseButtons { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent SetNameText { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> ProgressText { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent FragmentNameText { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent FragmentDescriptionText { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView ConfirmButton { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView CloseButton { get; private set; }
	}
}
