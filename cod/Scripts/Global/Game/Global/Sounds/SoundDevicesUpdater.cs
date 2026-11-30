using Core.Pool;
using Core.Updater;

namespace Game.Global.Sounds
{
	public class SoundDevicesUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _updateInterval = 5f;

		private SoundDevicesModel _soundDevicesModel;

		private AkDeviceDescriptionArray _devicesArray;

		private int? _inputDevicesCount;

		private int? _outputDevicesCount;

		private float _nextUpdateTime;

		public SoundDevicesUpdater Init(SoundDevicesModel soundDevicesModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateInput()
		{
		}

		private void UpdateOutput()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
