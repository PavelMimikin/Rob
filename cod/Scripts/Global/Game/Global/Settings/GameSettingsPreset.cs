using Core;
using Game.Global.Settings.StreamerMode;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Settings
{
	[CreateAssetMenu(fileName = "GameSettingsPreset", menuName = "ScriptableObjects/Settings/GamePreset")]
	public class GameSettingsPreset : ScriptableObject
	{
		[field: SerializeField]
		[field: Range(0.1f, 1f)]
		public float Sensitivity { get; private set; }

		[field: SerializeField]
		[field: Range(0.1f, 1f)]
		public float SensitivityAim { get; private set; }

		[field: SerializeField]
		public LocaleIdentifier Locale { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<SoundLocalizationDescription> SoundLocale { get; private set; }

		[field: SerializeField]
		public bool KeyMarker3DInHudSettings { get; private set; }

		[field: SerializeField]
		public bool HoldSprint { get; private set; }

		[field: SerializeField]
		public bool HoldCrouch { get; private set; }

		[field: SerializeField]
		public bool InvertMouseY { get; private set; }

		[field: SerializeField]
		public bool HoldAim { get; private set; }

		[field: SerializeField]
		public bool UseAutoRepeat { get; private set; }

		[field: SerializeField]
		public bool CloseInfoDialogOnCameraMove { get; private set; }

		[field: SerializeField]
		public bool VehicleAimPointEnabled { get; private set; }

		[field: SerializeField]
		public bool AimPointKickEnabled { get; private set; }

		[field: SerializeField]
		public HelicopterInputSetting HelicopterInputSetting { get; private set; }

		[field: SerializeField]
		public bool SoundIndications { get; private set; }

		[field: Header("Audio")]
		[field: SerializeField]
		public string SoundOutputDevice { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float MasterVolume { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float GameMusicVolume { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float RadioVolume { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float VoicesVolume { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float EffectsVolume { get; private set; }

		[field: SerializeField]
		public bool KeepAudioPlayingOnFocusLoss { get; private set; }

		[field: Header("Streaming Mode")]
		[field: SerializeField]
		public bool StreamerMode { get; private set; }

		[field: SerializeField]
		public StreamerCaptureBlockMode StreamerSoftware { get; private set; }

		[field: SerializeField]
		public string StreamerSoftwareIp { get; private set; }

		[field: SerializeField]
		public string StreamerSoftwarePort { get; private set; }

		[field: SerializeField]
		public string StreamerSoftwareSourceName { get; private set; }

		[field: Header("Debug")]
		[field: SerializeField]
		public bool Cinematic { get; private set; }
	}
}
