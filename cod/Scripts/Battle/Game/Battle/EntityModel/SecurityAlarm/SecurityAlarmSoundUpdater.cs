using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Building.Models;
using Game.Global.SoundEmit;
using Game.Locations;
using Models.Models.SecurityAlarm;

namespace Game.Battle.EntityModel.SecurityAlarm
{
	public class SecurityAlarmSoundUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private SecurityAlarmModel _securityAlarm;

		private SoundEmitter _soundEmitter;

		private LocationScreenViewModel _locationScreenViewModel;

		private BuildingEntityModel _buildingEntityModel;

		private bool _countDownStarted;

		private bool _isActive;

		private RegisterDisposable _soundRegisterDisposable;

		public SecurityAlarmSoundUpdater Init(SecurityAlarmModel securityAlarmModel, SoundEmitter soundEmitter, LocationScreenViewModel locationScreenViewModel, BuildingEntityModel buildingEntityModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void StopSound()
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
