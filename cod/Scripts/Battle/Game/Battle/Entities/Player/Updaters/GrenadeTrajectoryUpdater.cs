using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.Player;
using Models.Models.HitBoxes;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Utils.Extensions.SimpleDotPhysics.Types;

namespace Game.Battle.Entities.Player.Updaters
{
	public class GrenadeTrajectoryUpdater : IUpdater
	{
		private const int _collisionsCount = 0;

		private const SimpleDotPhysicsState _flyPhysicsState = SimpleDotPhysicsState.Normal;

		private readonly GrenadePathModel _pathModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly RaycastModel _raycastModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly PlayerRotationInputModel _playerRotationInputModel;

		public GrenadeTrajectoryUpdater(GrenadePathModel pathModel, IBattleEntitiesModel battleEntitiesModel, PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, HitBoxesModel hitBoxesModel, PlayerRotationInputModel playerRotationInputModel, TimeModel timeModel)
		{
		}

		private long GetMaxTriggerTimer()
		{
			return 0L;
		}

		public void Update()
		{
		}
	}
}
