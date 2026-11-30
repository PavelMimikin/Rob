using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.Models.BattleCharacter;
using Models.Models.GrenadeFlyPhysics;
using Models.Models.GrenadeTransform;
using Models.Models.GrenadeTrigger;
using Models.Models.GrenadeTriggerQueueModels;
using Models.Models.HitBoxes;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.Raycast;
using Models.Models.Velocity;
using Models.Models.WorldEntities;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.Utils.Extensions
{
	public static class GrenadeExtensions
	{
		private static readonly List<PhysicsBodyId> _queryResult;

		private static readonly HashSet<PhysicsBodyId> _debugBattleCharactersBodies;

		private static readonly HashSet<PhysicsBodyId> _debugNonBattleCharactersBodies;

		private static readonly HashSet<PhysicsBodyId> _ignoreBodies;

		public static void SearchEntitiesForInstantDamageBroadPhase(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, HashSet<PhysicsBodyId> battleCharactersBodiesResult, HashSet<PhysicsBodyId> nonBattleCharactersBodiesResult)
		{
		}

		public static void SearchBattleCharactersForInstantBlindEffectBroadPhase(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, HashSet<PhysicsBodyId> battleCharactersBodiesResult)
		{
		}

		public static void SearchEntitiesForPeriodDamageBroadPhase(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, HashSet<PhysicsBodyId> battleCharactersBodiesResult, HashSet<PhysicsBodyId> nonBattleCharactersBodiesResult)
		{
		}

		private static bool TryAddBattleCharacterToBroadPhaseResult(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId, HashSet<PhysicsBodyId> battleCharactersBodiesResult)
		{
			return false;
		}

		private static bool TryAddBattleCharacterFromVehicleToBroadPhaseResult(PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodyId bodyId, HashSet<PhysicsBodyId> battleCharactersBodiesResult)
		{
			return false;
		}

		private static bool TryAddBattleCharacterFromHideObjectToBroadPhaseResult(PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodyId bodyId, HashSet<PhysicsBodyId> battleCharactersBodiesResult)
		{
			return false;
		}

		private static bool IsPossibleAddBattleCharacterToBroadPhaseResult(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		public static ValueTuple<bool, float, Vector3> CalculateInstantDamageInfoForBattleCharacterNarrowPhase(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, BattleCharacterModel battleCharacter)
		{
			return default(ValueTuple<bool, float, Vector3>);
		}

		public static ValueTuple<bool, float, Vector3> CalculateInstantBlindInfoForBattleCharacterNarrowPhase(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, BattleCharacterModel battleCharacter)
		{
			return default(ValueTuple<bool, float, Vector3>);
		}

		public static bool CalculatePeriodDamageInfoForBattleCharacterNarrowPhase([In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, BattleCharacterModel battleCharacter)
		{
			return false;
		}

		public static bool CanInstantDamageCharacter(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, BattleCharacterModel characterModel)
		{
			return false;
		}

		public static bool CanPeriodDamageCharacter([In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, BattleCharacterModel characterModel)
		{
			return false;
		}

		public static bool CanInstantBlindCharacter(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, BattleCharacterModel characterModel)
		{
			return false;
		}

		public static void DebugBattleCharactersInstantDamage(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, Func<BattleCharacterModel, BattleCharacterModel> serverToSimulatedFunc, List<ValueTuple<bool, Vector3>> battleCharactersResult)
		{
		}

		public static void DebugBattleCharactersInstantBlindEffect(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, [In][IsReadOnly] ref Vector3 searchPosition, float searchRadius, Func<BattleCharacterModel, BattleCharacterModel> serverToSimulatedFunc, List<ValueTuple<bool, Vector3>> battleCharactersResult)
		{
		}

		private static void CalculateNarrowPhaseRaycastParams(BattleCharacterModel battleCharacter, HitBoxData[] hitBoxesNodes, HitBoxPartData[] hitBoxesParts, HitBoxShapesData hitBoxShapes, WorldEntitiesModel worldEntitiesModel, HashSet<PhysicsBodyId> ignoreBodies, out Vector3 raycastTarget)
		{
			raycastTarget = default(Vector3);
		}

		public static void MakeGrenadeSleep(long now, GrenadeTransformModel transform, VelocityModel sourceVelocity, IPrimitiveModel<long> sourceTs, GrenadeFlyPhysicsModel flyPhysics)
		{
		}

		public static Vector3 CalculateGrenadeThrowPosition([In][IsReadOnly] ref Vector3 characterPosition, [In][IsReadOnly] ref Vector3 characterRightVector, float crouchModifier, BattleCharacterConfig battleCharacterConfig)
		{
			return default(Vector3);
		}

		public static Vector3 CalculateGrenadeThrowVelocity([In][IsReadOnly] ref Vector3 lookDirection, [In][IsReadOnly] ref Vector3 characterRightVector)
		{
			return default(Vector3);
		}

		public static bool IsCanTriggerGrenadeWithHeavyEffects(GrenadeTriggerModel trigger, PhysicsQueueData<GrenadeTriggerHeavyEffectItem> heavyEffectsQueue, int expectedHeavyEffectsTotalCount)
		{
			return false;
		}

		public static bool IsCanTriggerGrenadeWithLightEffects(GrenadeTriggerModel trigger)
		{
			return false;
		}
	}
}
