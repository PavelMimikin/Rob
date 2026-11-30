using AK.Wwise;
using UnityEngine;

namespace Game.Global.VoiceChat
{
	public class VoiceChatViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private float _muteRadius;

		[SerializeField]
		private float _unmuteRadius;

		[field: SerializeField]
		public Event BattleVoiceChatEvent { get; private set; }

		[field: SerializeField]
		public State DefaultState { get; private set; }

		[field: SerializeField]
		public State MuteAroundState { get; private set; }

		public long MinSpeakingTs { get; private set; }

		public float DefaultVolume { get; private set; }

		public float MuteSqrDistance { get; private set; }

		public float UnmuteSqrDistance { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
