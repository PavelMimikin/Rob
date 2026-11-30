using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Views
{
	public class KeyboardMouseSettingsSoundTabView : SettingsTabView
	{
		[field: SerializeField]
		public SliderView MasterVolumeSlider { get; private set; }

		[field: SerializeField]
		public SliderView GameMusicSlider { get; private set; }

		[field: SerializeField]
		public SliderView RadioSlider { get; private set; }

		[field: SerializeField]
		public SliderView VoicesSlider { get; private set; }

		[field: SerializeField]
		public SliderView EffectsSlider { get; private set; }

		[field: SerializeField]
		public ToggleStateView KeepAudioToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView SoundIndicationToggle { get; private set; }

		[field: SerializeField]
		public StepperView SoundOutputDevice { get; private set; }

		[field: Header("Voice chat")]
		[field: SerializeField]
		public SettingsElementView VoiceChatModeSettingsElement { get; private set; }

		[field: SerializeField]
		public StepperView VoiceChatMode { get; private set; }

		[field: SerializeField]
		public SliderView VoiceChatOutputVolume { get; private set; }

		[field: SerializeField]
		public SliderView VoiceChatInputVolume { get; private set; }

		[field: SerializeField]
		public StepperView VoiceChatInputDevice { get; private set; }

		[field: SerializeField]
		public ToggleStateView VoiceChatEchoCancellation { get; private set; }

		[field: SerializeField]
		public ToggleStateView VoiceChatNoiseSuppression { get; private set; }

		[field: SerializeField]
		public ToggleStateView VoiceChatAutoGain { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView BattleVoiceChatBinding { get; private set; }
	}
}
