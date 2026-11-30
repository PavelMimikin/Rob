using UnityEngine;

namespace Game.Global.Settings.VoiceChat
{
	[CreateAssetMenu(fileName = "VoiceChatSettingsPreset", menuName = "ScriptableObjects/Settings/VoiceChatSettingsPreset")]
	public class VoiceChatSettingsPreset : ScriptableObject
	{
		[field: SerializeField]
		public VoiceChatMode Mode { get; private set; }

		[field: SerializeField]
		public float OutputVolume { get; private set; }

		[field: SerializeField]
		public float InputVolume { get; private set; }

		[field: SerializeField]
		public string InputDevice { get; private set; }

		[field: SerializeField]
		public bool EchoCancellation { get; private set; }

		[field: SerializeField]
		public bool NoiseSuppression { get; private set; }

		[field: SerializeField]
		public bool AutoGain { get; private set; }
	}
}
