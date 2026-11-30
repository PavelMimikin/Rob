using System.Collections.Generic;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Grenade.Views;
using Game.Battle.Markers.Sound;
using Models.Models.HitBoxes;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeEntityViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public GrenadeEntityViewUpdater Init(GrenadeEntityModel entityModel, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, GrenadeView grenadeView, BattleScreenContent screenContent, GrenadeViewDescriptions grenadeViewDescriptions, GrenadeViewDescription grenadeViewDescription, TimeModel time, SoundMarkersModel soundMarkersModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
