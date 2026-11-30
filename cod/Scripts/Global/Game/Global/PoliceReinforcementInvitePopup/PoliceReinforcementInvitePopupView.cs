using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Global.PoliceReinforcementInvitePopup
{
	public class PoliceReinforcementInvitePopupView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _description;

		[SerializeField]
		private SlicedFilledImage _progressImage;

		[field: SerializeField]
		public ClickButtonView AcceptButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView DeclineButtonView { get; private set; }

		public void SetProgress(float value)
		{
		}

		public void SetText(LocalizedString text)
		{
		}
	}
}
