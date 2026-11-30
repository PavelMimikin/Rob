using Core.Updater;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAudio;
using Game.Global.EpicOnlineServices;
using Game.Global.Settings;
using Game.Global.Settings.VoiceChat;

namespace Game.Global.VoiceChat
{
	public class VoiceChatSettingsUpdater : IUpdater
	{
		private const string _disableEchoCancellation = "DisableEchoCancelation";

		private const string _disableNoiseSuppression = "DisableNoiseSupression";

		private const string _disableAutoGain = "DisableAutoGainControl";

		private readonly GameSetting _gameSettings;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCInterface _rtcInterface;

		private readonly RTCAudioInterface _audioInterface;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly OnSetInputDeviceSettingsCallback _onSetInputDeviceSettings;

		private VoiceChatMode? _voiceChatMode;

		private bool? _isEchoCancellationDisabled;

		private bool? _isNoiseSuppressionDisabled;

		private bool? _isAutoGainDisabled;

		private string _audioInputDeviceName;

		private bool _isRequesting;

		public VoiceChatSettingsUpdater(GameSetting gameSettings, EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateAudioInputSettings()
		{
		}

		private void OnSetInputDeviceSettings(ref OnSetInputDeviceSettingsCallbackInfo data)
		{
		}

		private void UpdateRtcSettings(out bool needReconnect)
		{
			needReconnect = default(bool);
		}

		private bool UpdateRtcSetting(string setting, ref bool? currentValue, bool value)
		{
			return false;
		}

		private void UpdateVoiceChatMode(out bool needReconnect)
		{
			needReconnect = default(bool);
		}
	}
}
