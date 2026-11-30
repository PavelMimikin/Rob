using System;
using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Mail.Views
{
	public class MailDialogListItemView : MonoBehaviour
	{
		public enum StatusState
		{
			Unread = 0,
			Read = 1,
			Selected = 2
		}

		public enum ExpirationState
		{
			Normal = 0,
			ExpiringSoon = 1
		}

		[field: SerializeField]
		public CompositeButtonView Select { get; private set; }

		[field: SerializeField]
		public EnumStateElement<MailDialogView.MailRealmState> RealmStateValue { get; private set; }

		[field: SerializeField]
		public EnumStateElement<StatusState> StatusStateValue { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent TitleText { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ExpirationState> ExpirationStateValue { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> ExpirationTimer { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> ReceivedTime { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView UnreadIndicatorView { get; private set; }

		[field: SerializeField]
		public Transform ItemsContainer { get; private set; }
	}
}
