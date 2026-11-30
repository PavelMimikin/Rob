using ClientCore.Time;
using Core.Updater;
using Game.Battle.LocationEffects;
using Models.Models.BattleCharacter;
using Models.Models.Fire;
using Models.Models.HitBoxes;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Models.ShotArgs;
using Models.Models.ShotResultModel;
using Models.Models.WeaponModel;
using Models.Physics.PhysicsBodies;

namespace Game.Battle.EntityModel.BattleCharacter.Shoot
{
	public class BattleCharacterPredictShotUpdater : IUpdater
	{
		private const long _lifetime = 1000L;

		private readonly PhysicsBodyId _bodyId;

		private readonly int _id;

		private readonly ShotArgsModel _shotArgsModel;

		private readonly TimeModel _time;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationHitsModel _locationHitsModel;

		private readonly ShotResultModel _shotResultModel;

		private readonly CharactersShotsModel _charactersShotsModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly IWeaponModel _weaponModel;

		private readonly RaycastModel _raycastModel;

		private readonly FireModel _fireModel;

		private long _lastShotTickIndex;

		private bool _wasFiring;

		public BattleCharacterPredictShotUpdater(BattleCharacterModel simulatedModel, TimeModel time, IBattleEntitiesModel battleEntitiesModel, LocationHitsModel locationHitsModel, CharactersShotsModel charactersShotsModel, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel)
		{
		}

		public void Update()
		{
		}
	}
}
