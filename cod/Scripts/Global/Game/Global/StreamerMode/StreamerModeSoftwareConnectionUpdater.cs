using Core;
using Core.Updater;
using Game.Global.Settings;
using Game.Global.Settings.StreamerMode;

namespace Game.Global.StreamerMode
{
	public class StreamerModeSoftwareConnectionUpdater : IUpdater
	{
		private const float _reconnectDelay = 5f;

		private readonly StreamerCaptureBlockMode _streamerSoftware;

		private readonly StreamerModeModel _streamerModeModel;

		private IStreamerCaptureBlockClient _client;

		private float _nextConnectionTime;

		private bool? _isCaptureAvailable;

		public StreamerModeSoftwareConnectionUpdater(GameSettingsModel settings, StreamerModeModel streamerModeModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateConnection()
		{
		}

		private void UpdateCaptureAvailable()
		{
		}

		private void SetCaptureAvailable(bool isCaptureAvailable)
		{
		}

		private void Error(StreamerSoftwareError error)
		{
		}

		private void Dispose()
		{
		}
	}
}
