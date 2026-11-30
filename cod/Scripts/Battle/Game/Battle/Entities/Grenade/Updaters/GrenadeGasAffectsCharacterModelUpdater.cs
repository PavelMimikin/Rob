using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.GrenadeTrigger;
using Models.Models.PhysicsBodies;
using Models.Physics.PhysicsBodies;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeGasAffectsCharacterModelUpdater : UpdaterPoolItem, IUpdater
	{
		private static readonly HashSet<PhysicsBodyId> _battleCharactersBroadPhaseResult;

		private static readonly HashSet<PhysicsBodyId> _nonBattleCharactersBroadPhaseResult;

		private GrenadeTriggerModel _grenadeTrigger;

		private ClientGrenadeTriggerModel _clientTriggerModel;

		private SetMovementModel _grenadePosition;

		private IBattleEntitiesModel _battleEntitiesModel;

		private GrenadeDescription _description;

		private long _effectDuration;

		private INow _now;

		private PhysicsBodiesModel _physicsBodiesModel;

		public GrenadeGasAffectsCharacterModelUpdater Init(BattleModel battleModel, GrenadeEntityModel grenadeEntity, INow now)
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
