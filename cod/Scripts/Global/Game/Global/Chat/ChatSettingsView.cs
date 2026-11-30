using UI;
using UnityEngine;

namespace Game.Global.Chat
{
	public class ChatSettingsView : MonoBehaviour
	{
		[field: SerializeField]
		public StepperView SystemChatDuplicateMessagesInGeneral { get; private set; }

		[field: SerializeField]
		public ToggleStateView SystemChatDuplicateClanMessages { get; private set; }

		[field: SerializeField]
		public ToggleStateView SystemChatDuplicatePartyMessages { get; private set; }

		[field: SerializeField]
		public ToggleStateView SystemChatDuplicateBattleMessages { get; private set; }

		[field: SerializeField]
		public ToggleStateView SystemChatDuplicateSystemMessages { get; private set; }

		[field: SerializeField]
		public ToggleStateView SystemChatBadWordFilter { get; private set; }

		[field: SerializeField]
		public ToggleStateView MarkChatsAsUnread { get; private set; }

		[field: SerializeField]
		public ToggleStateView PlaySoundOnNewMessage { get; private set; }

		[field: SerializeField]
		public ToggleStateView ShowMiniChat { get; private set; }

		[field: SerializeField]
		public ClickButtonView OpenBlackListButton { get; private set; }

		[field: SerializeField]
		public ToggleStateView[] ChatSettingsToggles { get; private set; }
	}
}
