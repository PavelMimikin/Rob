using UnityEngine;

namespace Game.Global.Chat
{
	[CreateAssetMenu(fileName = "ChatSettingsPreset", menuName = "ScriptableObjects/Settings/ChatSettingsPreset")]
	public class ChatSettingsPreset : ScriptableObject
	{
		[field: SerializeField]
		public SystemChatSetting GeneralChatDuplicationOption { get; private set; }

		[field: SerializeField]
		public bool SystemDuplication { get; private set; }

		[field: SerializeField]
		public bool ClanDuplication { get; private set; }

		[field: SerializeField]
		public bool PartyDuplication { get; private set; }

		[field: SerializeField]
		public bool BattleDuplication { get; private set; }

		[field: SerializeField]
		public bool BadWordFilter { get; private set; }

		[field: SerializeField]
		public bool ShowMiniChat { get; private set; }

		[field: SerializeField]
		public bool PlaySoundWhenNewMessageArrived { get; private set; }

		[field: SerializeField]
		public bool ShowHudNotificationWhenNewMessageArrived { get; private set; }
	}
}
