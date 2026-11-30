using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.LookDirection;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PrimitiveModel;
using Models.Models.VectorInput;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "character", "moveInput", "lookDirectionInput", "hasMovementIntention" })]
	public class CharacterControllerInputSystem : System<ValueTuple<int, CharacterControllerModel, VectorInputModel, LookDirectionModel, IPrimitiveModel<bool>>>
	{
		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public CharacterControllerInputSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private static void WriteInputToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, [In][IsReadOnly] ref Vector2 moveInput, [In][IsReadOnly] ref Vector3 lookInput)
		{
		}
	}
}
