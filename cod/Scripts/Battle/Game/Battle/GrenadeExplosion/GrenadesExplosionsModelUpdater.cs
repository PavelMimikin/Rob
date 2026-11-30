using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.HitBoxes;
using Models.Models.PhysicsBodies;
using Models.Models.Raycast;
using Models.Physics.PhysicsBodies;
using Models.References.Grenade;

namespace Game.Battle.GrenadeExplosion
{
	public class GrenadesExplosionsModelUpdater : UpdaterPoolItem, IUpdater
	{
		private static readonly HashSet<PhysicsBodyId> _battleCharactersBroadPhaseResult;

		private static readonly HashSet<PhysicsBodyId> _nonBattleCharactersBroadPhaseResult;

		private IBattleEntitiesModel _battleEntitiesModel;

		private PhysicsBodiesModel _physicsBodiesModel;

		private GrenadesExplosionsModel _grenadesExplosionsModel;

		private ClientGrenadeTriggerModel _grenadeTriggerModel;

		private SetMovementModel _movementModel;

		private GrenadeDescription _description;

		private HitBoxesModel _hitBoxesModel;

		private RaycastModel _raycastModel;

		private INow _now;

		public GrenadesExplosionsModelUpdater Init(BattleModel battleModel, GrenadeEntityModel grenadeEntityModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, INow now)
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
