using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Global.PopupNotificationDialog
{
	public class PopupNotificationDialogView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform progressRect;

		private bool _hasAttention;

		private LocalizedString _wasAttention;

		[field: SerializeField]
		public ClickButtonView AcceptButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView DeclineButtonView { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Description { get; private set; }

		public void SetProgress(float val)
		{
		}

		public void SetText(LocalizedString text)
		{
		}
	}
}
