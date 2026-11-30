using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.SecurityAlarm;
using Game.Battle.ParticleUtility;
using Game.Common;
using Game.Locations;
using Models.Models.BuildingModel;
using Models.Models.PhysicsScene;

namespace Game.Battle.EntityModel.Building
{
	public class CameraViewsUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public CameraViewsUpdater Init(BattleModel battleModel, IBuildingModel serverModel, CameraViewDescriptions cameraViewDescriptions, LocationScreenViewModel locationScreenViewModel, PhysicsSceneModel physicsSceneModel, ParticleSpawner particleSpawner, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
