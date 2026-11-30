using System.Numerics;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Player.Shoot;
using Models.HitBox.Data;
using Models.Models.HitBoxes;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.Raycast;
using Models.Models.SphereCast;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;
using Models.References;
using Models.References.Weapon;

namespace Game.Battle.Entities.Player.Updaters
{
	public class ShotBlockedUpdater : IUpdater
	{
		private const float _eps = 0.001f;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly ShotBlockedModel _shotBlockedModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly RaycastModel _raycastModel;

		private readonly SphereCastModel _sphereCastModel;

		private readonly INow _now;

		private readonly RaycastResult _raycastResult;

		public ShotBlockedUpdater(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, INow now)
		{
		}

		public void Update()
		{
		}

		private HitBoxesData GetHitBoxesData()
		{
			return null;
		}

		private static Vector3 CalculateShotPosition(Vector3 transformPosition, Quaternion rotation, CharacterCrouchModel crouchModel, IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon)
		{
			return default(Vector3);
		}

		private bool IsBlockingContact(PhysicsBodyId bodyId)
		{
			return false;
		}
	}
}
