using AK.Wwise;
using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Global.SoundEmit;
using Models.Models.Camera;

namespace Game.Battle.EntityModel.Building
{
	public class CameraDetectSoundUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private CameraModel _cameraModel;

		private CameraEntityView _cameraEntityView;

		private IComponentInstantiateContent<SoundEmitterView> _soundEmitter;

		private Event _cameraDetected;

		private bool _isIncreasing;

		private int _markerId;

		private int _wasProgress;

		private IDisposableContent<SoundEmitterView> _disposableContent;

		public CameraDetectSoundUpdater Init(CameraModel cameraModel, CameraEntityView cameraEntityView, IComponentInstantiateContent<SoundEmitterView> soundEmitter, Event cameraDetected)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateIncreasing(bool isIncreasing)
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
