using System;
using System.Collections.Generic;
using System.Numerics;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.BattleCharacter;
using Models.Models.HitBoxes;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Models.WorldEntities;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeTargetsDebugViewUpdater : IUpdater
	{
		private readonly SetMovementModel _setMovement;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly RaycastModel _raycastModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GrenadeDescription _grenadeDescription;

		private readonly bool _enabled;

		private readonly List<ValueTuple<bool, Vector3>> _battleCharactersDebugResult;

		public GrenadeTargetsDebugViewUpdater(SetMovementModel setMovement, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, IBattleEntitiesModel battleEntitiesModel, GrenadeDescription grenadeDescription, bool enabled)
		{
		}

		public void Update()
		{
		}

		private BattleCharacterModel FromServerToSimulatedBattleCharacter(BattleCharacterModel server)
		{
			return null;
		}
	}
}
