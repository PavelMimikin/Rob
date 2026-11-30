using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.CharacterController;
using Models.Models.BattleCharacterContactEventsModel;
using Models.Models.CharacterController;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Utils.Collections.EventsSet;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "character", "physicsContactEvents" })]
	public class CharacterControllerAirObstaclesSystem : System<ValueTuple<int, CharacterControllerModel, IEventsSet<BattleCharacterContactEventData>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly float _tickDeltaTime;

		private readonly IEventsSet<CharacterControllerAirVelocityYChangedEvent> _airVelocityYChangeEvents;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		private const float _eps = 1E-05f;

		public CharacterControllerAirObstaclesSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, IEventsSet<CharacterControllerAirVelocityYChangedEvent> airVelocityYChangeEvents, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void UpdateCharacterAirVelocityY(CharacterControllerModel character, IEventsSet<BattleCharacterContactEventData> physicsContactEvents, [In][IsReadOnly] ref Vector3 recalculatedByPhysicsLinearVelocity, PhysicsDebugBattleCharacterTickData physicsDebug)
		{
		}

		private void UpdateCharacterHorizontalVelocity(CharacterControllerModel character, [In][IsReadOnly] ref Vector3 recalculatedByPhysicsLinearVelocity)
		{
		}

		private static void WriteVerticalVelocityChangeEventDataToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, ref CharacterControllerAirVelocityYChangedEvent eventData)
		{
		}
	}
}
