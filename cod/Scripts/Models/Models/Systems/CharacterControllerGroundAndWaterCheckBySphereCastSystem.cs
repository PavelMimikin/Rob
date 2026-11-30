using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterController;
using Models.Models.Knockdown;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.SphereCast;
using Models.Physics.SphereCast.Data;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "character", "battleCharacterState", "knockdownModel" })]
	public class CharacterControllerGroundAndWaterCheckBySphereCastSystem : System<ValueTuple<int, CharacterControllerModel, IBattleCharacterStateModel, KnockdownModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly float _tickDeltaTime;

		private readonly SphereCastModel _sphereCastModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		private readonly SphereCastResult _sphereCastResult;

		private const float _castLengthEps = 0.001f;

		public CharacterControllerGroundAndWaterCheckBySphereCastSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, SphereCastModel sphereCastModel, PhysicsBodiesModel physicsBodiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private float GetCastLength(CharacterControllerModel character, float castRadius)
		{
			return 0f;
		}

		private float GetGroundedCastLength(CharacterControllerModel character, float castRadius)
		{
			return 0f;
		}

		private float GetFallingCastLength(CharacterControllerModel character, float castRadius)
		{
			return 0f;
		}

		private static void WriteStateToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, CharacterControllerStateDescription characterState, bool isGroundAndWaterCheckState)
		{
		}

		private static void WriteSphereCastDataToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, [In][IsReadOnly] ref Vector3 sphereCastFrom, [In][IsReadOnly] ref Vector3 sphereCastDirection, float sphereCastLengthDefault, float sphereCastRadiusDefault, float sphereCastLengthVsCharacter, float sphereCastRadiusVsCharacter)
		{
		}

		private static void WriteWaterResultToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, [In][IsReadOnly] ref SphereCastHit hit, float waterSurfacePlaneDistance)
		{
		}

		private static void WriteGroundResultToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, [In][IsReadOnly] ref SphereCastHit hit)
		{
		}
	}
}
