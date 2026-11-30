using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.EventModel;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "character", "groundedEvent" })]
	public class CharacterControllerMovementTypeSystem : System<ValueTuple<int, CharacterControllerModel, IEventModel>>
	{
		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public CharacterControllerMovementTypeSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private CharacterMovementType GetCharacterMovementType(CharacterControllerModel character, IEventModel groundedEvent)
		{
			return CharacterMovementType.Disabled;
		}

		private static void WriteMovementTypeToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, CharacterMovementType movementType)
		{
		}
	}
}
