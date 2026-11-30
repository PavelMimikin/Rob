using UnityEngine;
using Utils.UiState;

namespace Game.Global.Chat
{
	public class ChatHudView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject NewNotification { get; private set; }

		[field: SerializeField]
		public MiniChatView MiniChat { get; private set; }

		[field: SerializeField]
		public StateElementBase StateByParty { get; private set; }
	}
}
