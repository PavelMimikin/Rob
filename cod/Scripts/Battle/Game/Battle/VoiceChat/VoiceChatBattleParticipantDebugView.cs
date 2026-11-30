using TMPro;
using UnityEngine;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleParticipantDebugView : MonoBehaviour
	{
		[field: SerializeField]
		public TMP_Text Name { get; private set; }

		[field: SerializeField]
		public TMP_Text DebugInfo { get; private set; }
	}
}
