using Cinemachine;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Equipment.Weapon;
using Models.Models.HitBoxes;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;

namespace Game.Battle.Entities.Player.Updaters
{
	public class BattleAimTargetUpdater : IUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly AimTargetModel _aimTargetModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly RaycastModel _raycastModel;

		private readonly CinemachineBrain _cinemachineBrain;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly float _maxRaycastDistance;

		public BattleAimTargetUpdater(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, CinemachineBrain cinemachineBrain, RaycastModel raycastModel, WeaponViewDescriptions weaponViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void RaycastTarget()
		{
		}
	}
}
