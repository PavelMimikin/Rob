using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Battle.PopUpPresentationDialog
{
	public class PopUpPresentationDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public ClickButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public ImageView Icon { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent[] Titles { get; private set; }

		[field: SerializeField]
		public Animation PresentationAnimation { get; private set; }

		[field: SerializeField]
		public AnimationClip FadeToBlackAnimationClip { get; private set; }

		[field: SerializeField]
		public AnimationClip PresentationAnimationClip { get; private set; }
	}
}
