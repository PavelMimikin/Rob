using Content.ContentWrappers;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.SecurityAlarm;
using Game.Battle.ParticleUtility;
using Game.Global.SoundEmit;
using Models.Models.Camera;
using Models.Models.SecurityAlarm;
using UnityEngine;

namespace Game.Battle.EntityModel.Building
{
	public class CameraStateUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private CameraModel _model;

		private CameraEntityView _view;

		private PooledLoadedComponentContent<ParticleSystem> _template;

		private ParticleSpawner _particleSpawner;

		private SoundEmitter _soundEmitter;

		private CameraViewDescriptions _cameraViewDescriptions;

		private Transform _transform;

		private SecurityAlarmModel _securityAlarmModel;

		private bool _isBroken;

		private bool _isWorking;

		public CameraStateUpdater Init(CameraModel model, SecurityAlarmModel securityAlarmModel, CameraEntityView view, PooledLoadedComponentContent<ParticleSystem> template, ParticleSpawner particleSpawner, SoundEmitter soundEmitter, CameraViewDescriptions cameraViewDescriptions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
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
